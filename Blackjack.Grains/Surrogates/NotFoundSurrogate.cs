using DannyGoodacre.Results;
using Orleans.Serialization.Cloning;

namespace Blackjack.Grains.Surrogates;

[GenerateSerializer]
[Alias("Blackjack.Grains.Surrogates.NotFoundSurrogate")]
public readonly record struct NotFoundSurrogate;

[RegisterConverter]
public sealed class NotFoundSurrogateConverter : IConverter<NotFound, NotFoundSurrogate>
{
    public NotFound ConvertFromSurrogate(in NotFoundSurrogate surrogate) => new();

    public NotFoundSurrogate ConvertToSurrogate(in NotFound value) => new();
}

[RegisterCopier]
public sealed class NotFoundCopier : ShallowCopier<NotFound>;

[GenerateSerializer]
[Alias("Blackjack.Grains.Surrogates.NotFoundSurrogate`1")]
public readonly record struct NotFoundSurrogate<T>;

[RegisterConverter]
public sealed class NotFoundSurrogateConverter<T> : IConverter<NotFound<T>, NotFoundSurrogate<T>>
{
    public NotFound<T> ConvertFromSurrogate(in NotFoundSurrogate<T> surrogate) => new();

    public NotFoundSurrogate<T> ConvertToSurrogate(in NotFound<T> value) => new();
}

[RegisterCopier]
public sealed class NotFoundCopier<T> : ShallowCopier<NotFound<T>>;
