using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNetCore.Identity;

namespace SellPoint.Infrastructure.Entities
{
    public class ApplicationUser : Microsoft.AspNetCore.Identity.IdentityUser
    {
        public bool IsBlocked { get; set; }
        public DateTime? LastLoginAt { get; set; }
        public bool IsApproved { get; set; } = false;
        public bool IsSuspended { get; set; } = false;  // Already exists
      
    }
}
