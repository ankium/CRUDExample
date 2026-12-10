using CRUDExample.Controllers;
using Entities;
using Microsoft.AspNetCore.Mvc.Filters;
using ServiceContracts.DTO;
using ServiceContracts.Enums;

namespace CRUDExample.Filters.ActionFilters
{
    public class PersonsListActionFilter : IActionFilter
    {
        private readonly ILogger<PersonsListActionFilter> _logger;
        public PersonsListActionFilter(ILogger<PersonsListActionFilter> logger)
        {
            _logger = logger;
        }
        void IActionFilter.OnActionExecuted(ActionExecutedContext context)
        {
            // To do: Add after logic here
            _logger.LogInformation("{FilterName}.{MethodName} method.",nameof(PersonsListActionFilter),nameof(IActionFilter.OnActionExecuted));
            // Get the controller instance from the context
            PersonsController personsController = (PersonsController)context.Controller;
            // Retrieve the action arguments from HttpContext.Items and set them in ViewData
            if (context.HttpContext.Items.ContainsKey("arguments"))
            {
                var arguments = context.HttpContext.Items["arguments"] as IDictionary<string, object?>;
                if (arguments != null)
                {
                    if (arguments.ContainsKey("searchBy"))
                    {
                        personsController.ViewData["CurrentSearchBy"] = arguments["searchBy"]?.ToString();
                    }

                    if (arguments.ContainsKey("searchString"))
                    {
                        personsController.ViewData["CurrentSearchString"] = arguments["searchString"]?.ToString();
                    }

                    if (arguments.ContainsKey("sortBy"))
                    {
                        personsController.ViewData["CurrentSortBy"] = arguments["sortBy"]?.ToString();
                    }
                    else
                    {
                        personsController.ViewData["CurrentSortBy"] = nameof(PersonResponse.PersonName);
                    }

                    if (arguments.ContainsKey("sortOrder"))
                    {
                        personsController.ViewData["CurrentSortOrder"] = arguments["sortOrder"]?.ToString();
                    }
                    else
                    {
                        personsController.ViewData["CurrentSortOrder"] = nameof(SortOrderOptions.ASC);
                    }
                }
            }
            //Search
            personsController.ViewBag.SearchFields = new Dictionary<string, string>()
            {
                {nameof(PersonResponse.PersonName),"Person Name"},
                {nameof(PersonResponse.Email),"Email"},
                {nameof(PersonResponse.DateOfBirth),"Date Of Birth"},
                {nameof(PersonResponse.Gender),"Gender"},
                {nameof(PersonResponse.CountryID),"Country"},
                {nameof(PersonResponse.Address),"Address"},
            };
        }

        void IActionFilter.OnActionExecuting(ActionExecutingContext context)
        {
            // To do: Add before logic here
            _logger.LogInformation("{FilterName}.{MethodName} method.", nameof(PersonsListActionFilter), nameof(IActionFilter.OnActionExecuting));
            // Store the action arguments in HttpContext.Items for later use
            context.HttpContext.Items["arguments"] = context.ActionArguments;
            // Validate the searchBy parameter
            if (context.ActionArguments.ContainsKey("searchBy"))
            {
                string? searchBy = Convert.ToString(context.ActionArguments["searchBy"]);
                // Validate the searchBy parameter
                if (!string.IsNullOrEmpty(searchBy))
                {
                    List<string> searchByoptions = new List<string>() {
                    nameof(PersonResponse.PersonName),
                    nameof(PersonResponse.Email),
                    nameof(PersonResponse.DateOfBirth),
                    nameof(PersonResponse.Gender),
                    nameof(PersonResponse.CountryID),
                    nameof(PersonResponse.Address)
                    };
                    // Check if the searchBy value is valid
                    if (searchByoptions.Any(temp => temp == searchBy) == false)
                    {
                        _logger.LogInformation($"searchBy actual value is {searchBy}.");
                        context.ActionArguments["searchBy"] = nameof(PersonResponse.PersonName);
                        _logger.LogInformation($"searchBy value is changed to {nameof(PersonResponse.PersonName)}.");
                    }
                }
            }
        }
    }
}
