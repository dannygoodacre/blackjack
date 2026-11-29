using DannyGoodacre.Results;
using Orleans.Serialization.Cloning;

namespace Blackjack.Grains.Surrogates;

[GenerateSerializer]
[Alias("Blackjack.Grains.Surrogates.SuccessSurrogate")]
public readonly record struct SuccessSurrogate;

[RegisterConverter]
public sealed class SuccessSurrogateConverter : IConverter<Success, SuccessSurrogate>
{
    public Success ConvertFromSurrogate(in SuccessSurrogate surrogate) => new();

    public SuccessSurrogate ConvertToSurrogate(in Success value) => new();
}

[RegisterCopier]
public sealed class SuccessCopier : ShallowCopier<Success>;

[GenerateSerializer]
[Alias("Blackjack.Grains.Surrogates.SuccessSurrogate`1")]
public readonly record struct SuccessSurrogate<T>([property: Id(0)] T Value);

[RegisterConverter]
public sealed class SuccessSurrogateConverter<T> : IConverter<Success<T>, SuccessSurrogate<T>>
{
    public Success<T> ConvertFromSurrogate(in SuccessSurrogate<T> surrogate) => new(surrogate.Value);

    public SuccessSurrogate<T> ConvertToSurrogate(in Success<T> value) => new(value.Value);
}

// The wrapper is immutable but the value may not be, so copy the value.
[RegisterCopier]
public sealed class SuccessCopier<T> : IDeepCopier<Success<T>>
{
    public Success<T>? DeepCopy(Success<T>? input, CopyContext context)
        => input is null ? null : new(context.DeepCopy(input.Value)!);
}
