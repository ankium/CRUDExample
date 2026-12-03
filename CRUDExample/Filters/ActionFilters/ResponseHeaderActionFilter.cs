using Microsoft.AspNetCore.Mvc.Filters;

namespace CRUDExample.Filters.ActionFilters
{
    public class ResponseHeaderActionFilter : IActionFilter
    {
        private readonly ILogger<ResponseHeaderActionFilter> _logger;
        private readonly string _Key;
        private readonly string _Value;
        public ResponseHeaderActionFilter(ILogger<ResponseHeaderActionFilter> logger, string key, string value)
        {
            _logger = logger;
            _Key = key;
            _Value = value;
        }
        public void OnActionExecuted(ActionExecutedContext context)
        {
            _logger.LogInformation("{FilterName}.{MethodName} method.", nameof(ResponseHeaderActionFilter), nameof(IActionFilter.OnActionExecuted));
            // Add the response header to the HTTP response
            context.HttpContext.Response.Headers[_Key] = _Value;
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            _logger.LogInformation("{FilterName}.{MethodName} method.", nameof(ResponseHeaderActionFilter), nameof(IActionFilter.OnActionExecuting));
        }
    }
}
