using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Threading.Tasks;

namespace PS_CORE.Attributes
{
    public class RefreshAttribute : Attribute, IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var excutedContext = await next(); // Thực thi api

            if (excutedContext.Result is ObjectResult objectResult)
                if (objectResult.Value.GetType().GetProperty("isOk").GetValue(objectResult.Value, null).ObjToString().ToLower().Equals("true"))
                {
                    DoRefresh(context);
                }
        }

        public void DoRefresh(ActionExecutingContext context)
        {
            return;
        }

    }
}
