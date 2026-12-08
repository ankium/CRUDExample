using Microsoft.AspNetCore.Mvc.Filters;

namespace CRUDExample.Filters.ActionFilters
{
    public class ResponseHeaderActionFilter : ActionFilterAttribute
    {
        private readonly string _Key;
        private readonly string _Value;
        public ResponseHeaderActionFilter(string key, string value, int order)
        {
            _Key = key;
            _Value = value;
            Order = order;
        }
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            await next(); // Call the next action filter or action method in the pipeline
            // Add the response header to the HTTP response
            context.HttpContext.Response.Headers[_Key] = _Value;
        }
    }
}
