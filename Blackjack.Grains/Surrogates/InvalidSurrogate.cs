using DannyGoodacre.Results;
using Orleans.Serialization.Cloning;

namespace Blackjack.Grains.Surrogates;

[GenerateSerializer]
[Alias("Blackjack.Grains.Surrogates.ValidationErrorSurrogate")]
public readonly record struct ValidationErrorSurrogate(
    [property: Id(0)] string Message,
    [property: Id(1)] string Code,
    [property: Id(2)] Dictionary<string, string>? Arguments);

[RegisterConverter]
public sealed class ValidationErrorSurrogateConverter : IConverter<ValidationError, ValidationErrorSurrogate>
{
    public ValidationError ConvertFromSurrogate(in ValidationErrorSurrogate surrogate)
        => new(surrogate.Message, surrogate.Code, surrogate.Arguments);

    public ValidationErrorSurrogate ConvertToSurrogate(in ValidationError value)
        => new(value.Message, value.Code, value.Arguments is null ? null : new Dictionary<string, string>(value.Arguments));
}

[RegisterCopier]
public sealed class ValidationErrorCopier : ShallowCopier<ValidationError>;

// ValidationState only exposes a read-only view of its errors, so it is rebuilt through AddError.
[GenerateSerializer]
[Alias("Blackjack.Grains.Surrogates.ValidationStateSurrogate")]
public readonly record struct ValidationStateSurrogate([property: Id(0)] Dictionary<string, List<ValidationError>> Errors);

[RegisterConverter]
public sealed class ValidationStateSurrogateConverter : IConverter<ValidationState, ValidationStateSurrogate>
{
    public ValidationState ConvertFromSurrogate(in ValidationStateSurrogate surrogate)
    {
        ValidationState state = new ValidationState();

        foreach ((string key, List<ValidationError> errors) in surrogate.Errors)
        {
            foreach (ValidationError error in errors)
            {
                state.AddError(key, error);
            }
        }

        return state;
    }

    public ValidationStateSurrogate ConvertToSurrogate(in ValidationState value)
        => new(value.Errors.ToDictionary(x => x.Key, x => x.Value.ToList()));
}

// ValidationState is mutable (AddError), so copies must not share it.
[RegisterCopier]
public sealed class ValidationStateCopier : IDeepCopier<ValidationState>
{
    public ValidationState? DeepCopy(ValidationState? input, CopyContext context)
    {
        if (input is null)
        {
            return null;
        }

        ValidationState copy = new ValidationState();

        copy.Merge(input);

        return copy;
    }
}

[GenerateSerializer]
[Alias("Blackjack.Grains.Surrogates.InvalidSurrogate")]
public readonly record struct InvalidSurrogate([property: Id(0)] ValidationState ValidationState);

[RegisterConverter]
public sealed class InvalidSurrogateConverter : IConverter<Invalid, InvalidSurrogate>
{
    public Invalid ConvertFromSurrogate(in InvalidSurrogate surrogate) => new(surrogate.ValidationState);

    public InvalidSurrogate ConvertToSurrogate(in Invalid value) => new(value.ValidationState);
}

[RegisterCopier]
public sealed class InvalidCopier : IDeepCopier<Invalid>
{
    public Invalid? DeepCopy(Invalid? input, CopyContext context)
        => input is null ? null : new(context.DeepCopy(input.ValidationState));
}

[GenerateSerializer]
[Alias("Blackjack.Grains.Surrogates.InvalidSurrogate`1")]
public readonly record struct InvalidSurrogate<T>([property: Id(0)] ValidationState ValidationState);

[RegisterConverter]
public sealed class InvalidSurrogateConverter<T> : IConverter<Invalid<T>, InvalidSurrogate<T>>
{
    public Invalid<T> ConvertFromSurrogate(in InvalidSurrogate<T> surrogate) => new(surrogate.ValidationState);

    public InvalidSurrogate<T> ConvertToSurrogate(in Invalid<T> value) => new(value.ValidationState);
}

[RegisterCopier]
public sealed class InvalidCopier<T> : IDeepCopier<Invalid<T>>
{
    public Invalid<T>? DeepCopy(Invalid<T>? input, CopyContext context)
        => input is null ? null : new(context.DeepCopy(input.ValidationState));
}
