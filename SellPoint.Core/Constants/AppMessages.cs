using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SellPoint.Core.Constants
{
    public static class AppMessages
    {
        public const string Unauthorized = "You are not authorized to perform this action.";
        public const string InvalidLogin = "Invalid email or password.";
        public const string VendorNotApproved = "Vendor account is not approved yet.";
        public const string OrderNotFound = "Order not found.";
    }
}
