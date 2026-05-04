using HighlyDeveloped.Core.Interfaces;
using HighlyDeveloped.Core.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
using Umbraco.Web.Mvc;

namespace HighlyDeveloped.Core.Controllers
{
    public class RegisterController : SurfaceController
    {
        private const string PARTIAL_VIEW_FOLDER = "~/Views/Partials/";
        private IEmailService _emailService;

        public RegisterController(IEmailService emailService)
        {
            _emailService = emailService;
        }

        public ActionResult RenderRegister()
        {
            var vm = new RegisterViewModel();
            return PartialView(PARTIAL_VIEW_FOLDER + "Register.cshtml", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult HandleRegister(RegisterViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return CurrentUmbracoPage();
            }

            var existingMember = Services.MemberService.GetByEmail(vm.EmailAddress);

            if(existingMember != null)
            {
                ModelState.AddModelError("Account Error", "There's already a user with that email address.");
                return CurrentUmbracoPage();
            }

            existingMember = Services.MemberService.GetByEmail(vm.UserName);

            if (existingMember != null)
            {
                ModelState.AddModelError("Account Error", "There's already a user with that user name, Please choose another user name.");
                return CurrentUmbracoPage();
            }

            var newMember = Services.MemberService.CreateMember(vm.UserName, vm.EmailAddress, $"{vm.FirstName} {vm.LastName}", "Member");

            newMember.PasswordQuestion = "";
            newMember.RawPasswordAnswerValue = "";

            Services.MemberService.Save(newMember);
            Services.MemberService.SavePassword(newMember, vm.Password);

            Services.MemberService.AssignRole(newMember.Id, "Normal User");

            var token = Guid.NewGuid().ToString();
            newMember.SetValue("emailVerifyToken", token);
            Services.MemberService.Save(newMember);

            try
            {
                _emailService.SendVerifyEmailAddressNotification(newMember.Email, token);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Failed to send verification email: " + ex.Message);
                return CurrentUmbracoPage();
            }

            TempData["status"] = "Ok";

            return RedirectToCurrentUmbracoPage();
        }
    
        public ActionResult RenderEmailVerification(string token)
        {
            var member = Services.MemberService.GetMembersByPropertyValue("emailVerifyToken", token).SingleOrDefault();
            if(member != null)
            {
                var alreadyVerified = member.GetValue<bool>("emailVerified");
                if(alreadyVerified)
                {
                    ModelState.AddModelError("Verified", "You've already verified your email address thanks!");
                    return PartialView(PARTIAL_VIEW_FOLDER + "EmailVerification.cshtml");
                }
                member.SetValue("emailVerified", true);
                member.SetValue("emailVerifiedDate", DateTime.Now);
                Services.MemberService.Save(member);

                TempData["status"] = "OK";
                return PartialView(PARTIAL_VIEW_FOLDER + "EmailVerification.cshtml");
            }

            ModelState.AddModelError("Error", "Apologies there has been some problem!");
            return PartialView(PARTIAL_VIEW_FOLDER + "EmailVerification.cshtml");
        }
    }
}
