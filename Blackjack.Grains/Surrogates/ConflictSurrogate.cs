using DannyGoodacre.Results;
using Orleans.Serialization.Cloning;

namespace Blackjack.Grains.Surrogates;

[GenerateSerializer]
[Alias("Blackjack.Grains.Surrogates.ConflictSurrogate")]
public readonly record struct ConflictSurrogate([property: Id(0)] string Message);

[RegisterConverter]
public sealed class ConflictSurrogateConverter : IConverter<Conflict, ConflictSurrogate>
{
    public Conflict ConvertFromSurrogate(in ConflictSurrogate surrogate) => new(surrogate.Message);

    public ConflictSurrogate ConvertToSurrogate(in Conflict value) => new(value.Message);
}

[RegisterCopier]
public sealed class ConflictCopier : ShallowCopier<Conflict>;

[GenerateSerializer]
[Alias("Blackjack.Grains.Surrogates.ConflictSurrogate`1")]
public readonly record struct ConflictSurrogate<T>([property: Id(0)] string Message);

[RegisterConverter]
public sealed class ConflictSurrogateConverter<T> : IConverter<Conflict<T>, ConflictSurrogate<T>>
{
    public Conflict<T> ConvertFromSurrogate(in ConflictSurrogate<T> surrogate) => new(surrogate.Message);

    public ConflictSurrogate<T> ConvertToSurrogate(in Conflict<T> value) => new(value.Message);
}

[RegisterCopier]
public sealed class ConflictCopier<T> : ShallowCopier<Conflict<T>>;
