using DannyGoodacre.Results;
using Orleans.Serialization.Cloning;

namespace Blackjack.Grains.Surrogates;

[GenerateSerializer]
[Alias("Blackjack.Grains.Surrogates.DomainErrorSurrogate")]
public readonly record struct DomainErrorSurrogate([property: Id(0)] string Message);

[RegisterConverter]
public sealed class DomainErrorSurrogateConverter : IConverter<DomainError, DomainErrorSurrogate>
{
    public DomainError ConvertFromSurrogate(in DomainErrorSurrogate surrogate) => new(surrogate.Message);

    public DomainErrorSurrogate ConvertToSurrogate(in DomainError value) => new(value.Message);
}

[RegisterCopier]
public sealed class DomainErrorCopier : ShallowCopier<DomainError>;

[GenerateSerializer]
[Alias("Blackjack.Grains.Surrogates.DomainErrorSurrogate`1")]
public readonly record struct DomainErrorSurrogate<T>([property: Id(0)] string Message);

[RegisterConverter]
public sealed class DomainErrorSurrogateConverter<T> : IConverter<DomainError<T>, DomainErrorSurrogate<T>>
{
    public DomainError<T> ConvertFromSurrogate(in DomainErrorSurrogate<T> surrogate) => new(surrogate.Message);

    public DomainErrorSurrogate<T> ConvertToSurrogate(in DomainError<T> value) => new(value.Message);
}

[RegisterCopier]
public sealed class DomainErrorCopier<T> : ShallowCopier<DomainError<T>>;
