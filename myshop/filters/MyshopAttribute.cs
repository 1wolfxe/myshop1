using Microsoft.AspNetCore.Mvc.Filters;

namespace myshop.filters
{
    public class MyshopAttribute : ActionFilterAttribute
    {

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var Email = context.HttpContext.Session.GetString("Email");
            if(string.IsNullOrEmpty(Email))
            {
                context.HttpContext.Response.Redirect("/Account/Login");
            }
            base.OnActionExecuting(context);
        }


    }
}
