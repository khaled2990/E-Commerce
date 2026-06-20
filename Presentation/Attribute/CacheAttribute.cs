using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using ServicesAbstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Attribute
{
    public class CacheAttribute(int timetolive = 90) : ActionFilterAttribute
    {
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            string key = CreateCacheKey(context.HttpContext.Request);
            ICacheService cacheService = context.HttpContext.RequestServices.GetRequiredService<ICacheService>();
            var cachevalue = await cacheService.GetAsync(key);
            if (cachevalue is not null)
            {
                context.Result = new ContentResult()
                {
                    Content = cachevalue,
                    ContentType = "application/json",
                    StatusCode = StatusCodes.Status200OK
                };
                return;
            }
            var ExecutingContext = await next.Invoke();
            if (ExecutingContext.Result is OkObjectResult result)
            {

                await cacheService.SetAsync(key, result.Value, TimeSpan.FromSeconds(timetolive));
            }
        }

        private string CreateCacheKey(HttpRequest request)
        {
            StringBuilder Key = new StringBuilder();
            Key.Append(request.Path + "?");
            foreach (var item in request.Query.OrderBy(q => q.Key))
            {
                Key.Append($"{item.Key}={item.Value}&");
            }
            return Key.ToString();
        }
    }
}
