using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SellPoint.Infrastructure.Data;
using SellPoint.Infrastructure.Entities;
using System.Linq;
using System.Threading.Tasks;

namespace SellingPoint.Controllers
{
    [Route("api/admin/vendors")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminVendorController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public AdminVendorController(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }



        // GET: api/admin/vendors/pending
        [HttpGet("pending")]
        public IActionResult GetPendingVendors()
        {
            var pendingVendors = _userManager.Users
                .Where(u => !u.IsApproved && !u.IsSuspended)
                .Select(u => new
                {
                    u.Id,
                    u.UserName,
                    u.Email,
                    u.IsApproved
                })
                .ToList();

            return Ok(pendingVendors);
        }
        [HttpGet("pendingAll")]
        public IActionResult GetAllPendingVendors()
        {
            var pendingVendors = _userManager.Users
                //.Where(u => !u.IsApproved && !u.IsSuspended)
                .Select(u => new
                {
                    u.Id,
                    u.UserName,
                    u.Email,
                    u.IsApproved,
                    u.IsSuspended
                })
                .ToList();

            return Ok(pendingVendors);
        }
        // POST: api/admin/vendors/approve/{vendorId}
        [HttpPost("approve/{vendorId}")]
        public async Task<IActionResult> ApproveVendor(string vendorId)
        {
            var vendor = await _userManager.FindByIdAsync(vendorId);
            if (vendor == null || vendor.IsSuspended)
                return NotFound("Vendor not found");

            vendor.IsApproved = true;
            var result = await _userManager.UpdateAsync(vendor);

            var vendortable =  _context.Vendors.FirstOrDefault(v => v.UserId == vendor.Id);
            vendortable.IsApproved = true;
            vendortable.ApprovedAt = DateTime.UtcNow;

            _context.Vendors.Update(vendortable);
            await _context.SaveChangesAsync();

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok("Vendor approved successfully");
        }

        // POST: api/admin/vendors/reject/{vendorId}
        [HttpPost("reject/{vendorId}")]
        public async Task<IActionResult> RejectVendor(string vendorId)
        {
            var vendor = await _userManager.FindByIdAsync(vendorId);
            if (vendor == null || vendor.IsSuspended)
                return NotFound("Vendor not found");

            vendor.IsApproved = false;
            var result = await _userManager.UpdateAsync(vendor);


            var vendortable = _context.Vendors.FirstOrDefault(v => v.UserId == vendor.Id);
            vendortable.IsApproved = false;
            vendortable.ApprovedAt = DateTime.UtcNow;

            _context.Vendors.Update(vendortable);
            await _context.SaveChangesAsync();

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok("Vendor rejected successfully");
        }

        // DELETE: api/admin/vendors/remove/{vendorId}
        [HttpPost("remove/{vendorId}")]
        public async Task<IActionResult> RemoveVendor(string vendorId)
        {
            var vendor = await _userManager.FindByIdAsync(vendorId);
            if (vendor == null || vendor.IsSuspended)
                return NotFound("Vendor not found");

            // Soft delete
            vendor.IsSuspended = true;
            vendor.IsApproved = false;
            var result = await _userManager.UpdateAsync(vendor);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok("Vendor removed successfully");
        }
    }
}
