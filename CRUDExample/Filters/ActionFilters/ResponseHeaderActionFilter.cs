using Microsoft.AspNetCore.Mvc.Filters;

namespace CRUDExample.Filters.ActionFilters
{
    public class ResponseHeaderActionFilterFactory : Attribute, IFilterFactory, IOrderedFilter
    {
        private string Key { get; set; }
        public string Value { get; set; }
        public int Order { get; set; }
        public ResponseHeaderActionFilterFactory(string key, string value, int order = 0)
        {
            Key = key;
            Value = value;
            Order = order;
        }

        public bool IsReusable => false;

        // Controller -> FilterFactory -> Filter
        public IFilterMetadata CreateInstance(IServiceProvider serviceProvider)
        {
            var filter = serviceProvider.GetRequiredService<ResponseHeaderActionFilter>();
            filter.Key = this.Key;
            filter.Value = this.Value;
            filter.Order = this.Order;
            return filter;
        }
    }
    public class ResponseHeaderActionFilter : IAsyncActionFilter, IOrderedFilter
    {
        public required string Key { get; set; }
        public required string Value { get; set; }
        public int Order { get; set; }
        private readonly ILogger<ResponseHeaderActionFilter> _logger;
        public ResponseHeaderActionFilter(ILogger<ResponseHeaderActionFilter> logger)
        {
            _logger = logger;
        }
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            _logger.LogInformation("{TranceIdentifier}.{FilterName}.{MethodName} Method - Before - {Key}:{Value}", context.HttpContext.TraceIdentifier,nameof(ResponseHeaderActionFilter), nameof(OnActionExecutionAsync),Key,Value);

            // Call the next action filter or action method in the pipeline
            await next();

            // Add the response header to the HTTP response
            context.HttpContext.Response.Headers[Key] = Value;
            _logger.LogInformation("{TranceIdentifier}.{FilterName}.{MethodName} Method - After - {Key}:{Value}", context.HttpContext.TraceIdentifier, nameof(ResponseHeaderActionFilter), nameof(OnActionExecutionAsync), Key, Value);
        }
    }
}
