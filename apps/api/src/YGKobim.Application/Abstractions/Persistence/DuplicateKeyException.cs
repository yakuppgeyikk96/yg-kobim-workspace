namespace YGKobim.Application.Abstractions.Persistence;

/// <summary>Thrown by <see cref="IUnitOfWork"/> when a save breaks a unique constraint.</summary>
public sealed class DuplicateKeyException(Exception innerException)
    : Exception("A unique constraint was violated.", innerException);
