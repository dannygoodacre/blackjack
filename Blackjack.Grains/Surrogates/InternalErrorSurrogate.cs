using DannyGoodacre.Results;
using Orleans.Serialization.Cloning;

namespace Blackjack.Grains.Surrogates;

[GenerateSerializer]
[Alias("Blackjack.Grains.Surrogates.ErrorSurrogate")]
public readonly record struct ErrorSurrogate(
    [property: Id(0)] string Message,
    [property: Id(1)] string Code,
    [property: Id(2)] Exception? Exception);

[RegisterConverter]
public sealed class ErrorSurrogateConverter : IConverter<Error, ErrorSurrogate>
{
    public Error ConvertFromSurrogate(in ErrorSurrogate surrogate) => new(surrogate.Message, surrogate.Code, surrogate.Exception!);

    public ErrorSurrogate ConvertToSurrogate(in Error value) => new(value.Message, value.Code, value.Exception);
}

[RegisterCopier]
public sealed class ErrorCopier : ShallowCopier<Error>;

[GenerateSerializer]
[Alias("Blackjack.Grains.Surrogates.InternalErrorSurrogate")]
public readonly record struct InternalErrorSurrogate([property: Id(0)] Error Error);

[RegisterConverter]
public sealed class InternalErrorSurrogateConverter : IConverter<InternalError, InternalErrorSurrogate>
{
    public InternalError ConvertFromSurrogate(in InternalErrorSurrogate surrogate) => new(surrogate.Error);

    public InternalErrorSurrogate ConvertToSurrogate(in InternalError value) => new(value.Error);
}

[RegisterCopier]
public sealed class InternalErrorCopier : ShallowCopier<InternalError>;

[GenerateSerializer]
[Alias("Blackjack.Grains.Surrogates.InternalErrorSurrogate`1")]
public readonly record struct InternalErrorSurrogate<T>([property: Id(0)] Error Error);

[RegisterConverter]
public sealed class InternalErrorSurrogateConverter<T> : IConverter<InternalError<T>, InternalErrorSurrogate<T>>
{
    public InternalError<T> ConvertFromSurrogate(in InternalErrorSurrogate<T> surrogate) => new(surrogate.Error);

    public InternalErrorSurrogate<T> ConvertToSurrogate(in InternalError<T> value) => new(value.Error);
}

[RegisterCopier]
public sealed class InternalErrorCopier<T> : ShallowCopier<InternalError<T>>;
