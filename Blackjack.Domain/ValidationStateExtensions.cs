using DannyGoodacre.Results;

namespace Blackjack.Web;

internal static class ValidationStateExtensions
{
    extension(ValidationState state)
    {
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
