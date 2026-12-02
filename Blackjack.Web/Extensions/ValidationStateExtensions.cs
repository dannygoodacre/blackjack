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

            foreach ((string key, IReadOnlyList<ValidationError> value) in state.Errors)
            {
                foreach (ValidationError error in value)
                {
                    modelState.AddModelError(key, error.Message);
                }
            }

            return new ValidationProblemDetails(modelState);
        }

        public IActionResult ToHttpResponse()
            => new BadRequestObjectResult(state.ToValidationProblemDetails());

        public bool IsNonEmptyGuid(Guid value, string name)
            => state.AddErrorIf(
                value != Guid.Empty,
                name,
                new ValidationError("Must not be empty.", "Required"));

        public bool IsNotNullEmptyOrWhitespace(string? value, string name)
            => state.AddErrorIf(
                !string.IsNullOrWhiteSpace(value),
                name,
                new ValidationError("Must not be null, empty, or whitespace.", "Required"));
    }
}
