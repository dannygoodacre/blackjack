namespace Blackjack.Grains;

/// <summary>
/// Thrown by <see cref="Blackjack.Grain.IEventStateUnit.SaveChangesAsync"/> when another writer changed the stream first.
/// </summary>
public sealed class StreamConflictException(Exception innerException)
    : Exception("The event stream was changed by another writer.", innerException);
