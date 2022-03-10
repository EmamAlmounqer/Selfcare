using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNet.Identity.Owin;

namespace LP.WSC.Documentation.Models
{
    // You can add profile data for the user by adding more properties to your ApplicationUser class, please visit http://go.microsoft.com/fwlink/?LinkID=317594 to learn more.
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
    public class ApplicationUser : IdentityUser
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
    {
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
        public async Task<ClaimsIdentity> GenerateUserIdentityAsync(UserManager<ApplicationUser> manager, string authenticationType)
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
        {
            // Note the authenticationType must match the one defined in CookieAuthenticationOptions.AuthenticationType
            var userIdentity = await manager.CreateIdentityAsync(this, authenticationType);
            // Add custom user claims here
            return userIdentity;
        }
    }

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
    {
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
        public ApplicationDbContext()
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
            : base("DefaultConnection", throwIfV1Schema: false)
        {
        }
        
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
        public static ApplicationDbContext Create()
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
        {
            return new ApplicationDbContext();
        }
    }
}