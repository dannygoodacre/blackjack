using DannyGoodacre.Results;
using Orleans.Serialization.Cloning;

namespace Blackjack.Grains.Surrogates;

[GenerateSerializer]
[Alias("Blackjack.Grains.Surrogates.CanceledSurrogate")]
public readonly record struct CanceledSurrogate;

[RegisterConverter]
public sealed class CanceledSurrogateConverter : IConverter<Canceled, CanceledSurrogate>
{
    public Canceled ConvertFromSurrogate(in CanceledSurrogate surrogate) => new();

    public CanceledSurrogate ConvertToSurrogate(in Canceled value) => new();
}

[RegisterCopier]
public sealed class CanceledCopier : ShallowCopier<Canceled>;

[GenerateSerializer]
[Alias("Blackjack.Grains.Surrogates.CanceledSurrogate`1")]
public readonly record struct CanceledSurrogate<T>;

[RegisterConverter]
public sealed class CanceledSurrogateConverter<T> : IConverter<Canceled<T>, CanceledSurrogate<T>>
{
    public Canceled<T> ConvertFromSurrogate(in CanceledSurrogate<T> surrogate) => new();

    public CanceledSurrogate<T> ConvertToSurrogate(in Canceled<T> value) => new();
}

[RegisterCopier]
public sealed class CanceledCopier<T> : ShallowCopier<Canceled<T>>;
