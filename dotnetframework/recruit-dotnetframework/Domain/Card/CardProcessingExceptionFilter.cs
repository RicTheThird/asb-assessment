using Microsoft.Extensions.Logging;
using recruit_dotnetframework.Domain;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Web.Http.Filters;

namespace recruit_dotnetframework.Filters
{
    public class CardProcessingExceptionFilter : ExceptionFilterAttribute
    {
        public override void OnException(HttpActionExecutedContext context)
        {
            if (context.Exception is CardProcessingException ex)
            {
                context.Response = context.Request.CreateResponse(
                    HttpStatusCode.BadRequest,
                    new { message = ex.Message }
                );

                Trace.WriteLine(ex.Message);
            }
        }
    }
}