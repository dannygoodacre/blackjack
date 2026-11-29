using DannyGoodacre.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Blackjack.Web;

internal static class ValidationStateExtensions
{
    extension(ValidationState state)
    {
        public ValidationProblemDetails ToValidationProblemDetails()
        {
            ModelStateDictionary modelState = new();

            foreach (var (key, value) in state.Errors)
            {
                foreach (var error in value)
                {
                    modelState.AddModelError(key, error.Message);
                }
            }

            return new ValidationProblemDetails(modelState);
        }

        public IActionResult ToHttpResponse()
            => new BadRequestObjectResult(state.ToValidationProblemDetails());

        public bool IsNonEmptyGuid(Guid value, string name)
        {
            if (value != Guid.Empty)
            {
                return true;
            }

            state.AddError(name, new ValidationError("Must not be empty.", "Required"));

            return false;
        }

        public bool IsNotNullEmptyOrWhitespace(string? value, string name)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                return true;
            }

            state.AddError(name, new ValidationError("Must not be null, empty, or whitespace.", "Required"));

            return false;
        }
    }
}
