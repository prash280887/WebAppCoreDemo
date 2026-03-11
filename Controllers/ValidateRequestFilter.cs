using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace WebAppCoreDemo.Controllers
{
    public class ValidateRequestFilter : IActionFilter
    {
        public void OnActionExecuted(ActionExecutedContext context)
        {
            throw new NotImplementedException();
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            if (context.ActionArguments.ContainsKey("id"))
            {
                int id = (int)context.ActionArguments["id"];
                if (id <= 0)
                {
                    context.Result = new BadRequestObjectResult("Id must be positive");
                }
            }
        }
    }
}
