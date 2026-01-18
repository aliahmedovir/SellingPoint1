using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SellPoint.Core.Entities;
using SellPoint.Infrastructure.Data;
using SellPoint.Infrastructure.Entities;
using SellPoint.Shared.DTOs;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IConfiguration _configuration;
    private readonly ApplicationDbContext _context;



    public AuthController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, IConfiguration configuration, ApplicationDbContext context)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _configuration = configuration;
        _context = context;
    }

    // REGISTER
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto model)
    {
        var userExists = await _userManager.FindByEmailAsync(model.Email);
        if (userExists != null)
            return BadRequest("User already exists!");

        var user = new ApplicationUser
        {
            Email = model.Email,
            UserName = model.UserName,
            IsBlocked = false,
            IsApproved = model.Role == "Customer" // Customer auto-approved
        };

        var result = await _userManager.CreateAsync(user, model.Password);
        if (!result.Succeeded)
            return BadRequest(result.Errors);

        if (!string.IsNullOrEmpty(model.Role) && await _roleManager.RoleExistsAsync(model.Role))
        {
            await _userManager.AddToRoleAsync(user, model.Role);
        }
        if (model.Role == "Vendor")
        {
            var vendor = new Vendor
            {

                OwnerName = model.UserName,
                ContactEmail = model.Email,
                StoreName = "",
                StoreDescription = "",
                ContactPhone = "00000",
                UserId = user.Id,
                IsApproved = false, // Admin approval required
                IsActive = true,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
                TotalRevenue = 0
            };

            _context.Vendors.Add(vendor);
            await _context.SaveChangesAsync();
        }

        if (model.Role == "Customer")
        {
            var cust = new Customer
            {
                FullName = model.UserName,
                Email = model.Email,
                PhoneNumber = "",
                Address = "",      
                City = "",
                Country = "",
                PostalCode = "",
                TotalOrders = 0,
                TotalSpent = 0,
                UserId = user.Id,
                IsActive = true,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = "System"
            };

            _context.Customers.Add(cust);
            await _context.SaveChangesAsync();
        }
        return Ok("User registered successfully! " +
                  (user.IsApproved ? "" : "Waiting for admin approval."));
        
    }

    // LOGIN
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto model)
    {
        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null || !await _userManager.CheckPasswordAsync(user, model.Password))
            return Unauthorized("Invalid credentials");

        if (user.IsBlocked)
            return Unauthorized("User is blocked");

        if (!user.IsApproved)
            return Unauthorized("User not approved by admin yet");

        var roles = await _userManager.GetRolesAsync(user);

        var authClaims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.UserName),
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        foreach (var role in roles)
        {
            authClaims.Add(new Claim(ClaimTypes.Role, role));
        }

        var jwtSettings = _configuration.GetSection("JwtSettings");
        var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]));

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            expires: DateTime.Now.AddMinutes(Convert.ToDouble(jwtSettings["DurationInMinutes"])),
            claims: authClaims,
            signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
        );

        return Ok(new AuthResponseDto
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            Expiration = token.ValidTo
        });
    }




    // ================= VIEW PROFILE =================
    [Authorize]
    [HttpGet("profile")]
    public async Task<IActionResult> GetProfile()
    {
        var userId = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                     ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null) return Unauthorized();

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return NotFound("User not found");

        return Ok(new
        {
            user.Id,
            user.UserName,
            user.Email,
            user.IsApproved,
            user.IsBlocked
        });
    }

    // ================= UPDATE PROFILE =================
    [Authorize]
    [HttpPut("profile")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto model)
    {
        var userId = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                     ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null) return Unauthorized();

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return NotFound("User not found");

        // Update username & email
        if (!string.IsNullOrEmpty(model.UserName))
            user.UserName = model.UserName;

        if (!string.IsNullOrEmpty(model.Email))
            user.Email = model.Email;

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
            return BadRequest(result.Errors);

        return Ok("Profile updated successfully");
    }

    // ================= CHANGE PASSWORD =================
    [Authorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto model)
    {
        var userId = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                      ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null) return Unauthorized();

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return NotFound("User not found");

        var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
        if (!result.Succeeded)
            return BadRequest(result.Errors);

        return Ok("Password changed successfully");
    }


   
    //[Authorize(Roles = "Admin")]
    //[HttpGet("pending-users")]
    //public IActionResult GetPendingUsers()
    //{
    //    var users = _userManager.Users
    //        .Where(u => !u.IsApproved)
    //        .Select(u => new { u.Id, u.UserName, u.Email, u.IsApproved
    //        })
    //        .ToList();

    //    return Ok(users);
    //}

    //// APPROVE USER (Admin only)
    //[Authorize(Roles = "Admin")]
    //[HttpPost("approve-user/{userId}")]
    //public async Task<IActionResult> ApproveUser(string userId)
    //{
    //    var user = await _userManager.FindByIdAsync(userId);
    //    if (user == null) return NotFound("User not found");

    //    user.IsApproved = true;
    //    await _userManager.UpdateAsync(user);

    //    return Ok("User approved successfully");
    //}
//}
}
