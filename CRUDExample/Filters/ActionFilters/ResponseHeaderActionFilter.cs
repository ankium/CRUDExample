using Microsoft.AspNetCore.Mvc.Filters;

namespace CRUDExample.Filters.ActionFilters
{
    public class ResponseHeaderActionFilter : IAsyncActionFilter,IOrderedFilter
    {
        private readonly ILogger<ResponseHeaderActionFilter> _logger;
        private readonly string _Key;
        private readonly string _Value;
        public ResponseHeaderActionFilter(ILogger<ResponseHeaderActionFilter> logger, string key, string value, int order)
        {
            _logger = logger;
            _Key = key;
            _Value = value;
            Order = order;
        }

        public int Order { get; set; }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            _logger.LogInformation("{FilterName}.{MethodName} method - before.", nameof(ResponseHeaderActionFilter), nameof(OnActionExecutionAsync));
            await next(); // Call the next action filter or action method in the pipeline
            _logger.LogInformation("{FilterName}.{MethodName} method - after.", nameof(ResponseHeaderActionFilter), nameof(OnActionExecutionAsync));
            // Add the response header to the HTTP response
            context.HttpContext.Response.Headers[_Key] = _Value;
        }
    }
}
