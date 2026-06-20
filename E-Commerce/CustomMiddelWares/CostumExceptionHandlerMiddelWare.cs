using DomainLayer.Exceptions;
using Microsoft.AspNetCore.Http.HttpResults;
using Shared.ErrorModels;

namespace E_Commerce.CustomMiddelWares
{
    public class CostumExceptionHandlerMiddelWare
    {
        private readonly RequestDelegate next;
        private readonly ILogger<CostumExceptionHandlerMiddelWare> logger;

        public CostumExceptionHandlerMiddelWare(RequestDelegate Next,ILogger<CostumExceptionHandlerMiddelWare> logger )
        {
            next = Next;
            this.logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                 await next.Invoke(context);
                if(context.Response.StatusCode== StatusCodes.Status404NotFound)
                {
                    var massage = new ErrorToReturn()
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = $"EndPoint {context.Request.Path} is Not Found"
                    };
                   await context.Response.WriteAsJsonAsync(massage);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "SomeThing Went Wrong");
                context.Response.StatusCode = ex switch
                {
                    NotFoundException=> StatusCodes.Status404NotFound,
                    _=> StatusCodes.Status500InternalServerError
                };

                context.Response.ContentType= "application/json";

                var massage = new ErrorToReturn()
                {
                    StatusCode= context.Response.StatusCode,
                    Message= ex.Message 
                };

                await  context.Response.WriteAsJsonAsync(massage);

            }
        }
    }
}
