using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace LMSystem.Controllers
{
    // Any controller that inherits from this one requires an authenticated
    // admin session; otherwise the request is redirected to the login page.
    public class BaseController : Controller
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var username = HttpContext.Session.GetString("AdminUsername");
            if (string.IsNullOrEmpty(username))
            {
                context.Result = new RedirectToActionResult("Login", "Account", new { returnUrl = HttpContext.Request.Path });
                return;
            }

            base.OnActionExecuting(context);
        }
    }
}
