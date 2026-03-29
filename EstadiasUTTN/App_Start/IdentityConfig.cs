using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;

namespace EstadiasUTTN.App_Start
{
    //public class IdentityConfig
    //{
    //    public class ApplicationSignInManager : SignInManager<ApplicationUser, string>
    //    {
    //        public ApplicationSignInManager(ApplicationUserManager userManager, IAuthenticationManager authenticationManager)
    //            : base(userManager, authenticationManager)
    //        {
    //        }

    //        public override Task<ClaimsIdentity> CreateUserIdentityAsync(ApplicationUser user)
    //        {
    //            return user.GenerateUserIdentityAsync((ApplicationUserManager)UserManager);
    //        }

    //        public static ApplicationSignInManager Create(IdentityFactoryOptions<ApplicationSignInManager> options, IOwinContext context)
    //        {
    //            return new ApplicationSignInManager(context.GetUserManager<ApplicationUserManager>(), context.Authentication);
    //        }
    //    }
    //}
}