using Pure.HashCodes.Abstractions;

namespace Pure.Collections.Generic;

internal sealed record EqualityComparerByDeterminedHash<T> : IEqualityComparer<T>
{
    private readonly Func<T, IDeterminedHash> _determinedHashFactory;

    public EqualityComparerByDeterminedHash(
        Func<T, IDeterminedHash> determinedHashFactory
    )
    {
        _determinedHashFactory = determinedHashFactory;
    }

    public bool Equals(T? x, T? y)
    {
        return _determinedHashFactory(x!).SequenceEqual(_determinedHashFactory(y!));
    }

    public int GetHashCode(T obj)
    {
        HashCode hash = new();
        hash.AddBytes(_determinedHashFactory(obj).ToArray());
        return hash.ToHashCode();
    }

    public bool Equals(EqualityComparerByDeterminedHash<T>? other)
    {
        throw new NotSupportedException();
    }

    public override int GetHashCode()
    {
        throw new NotSupportedException();
    }

    public override string ToString()
    {
        throw new NotSupportedException();
    }
}
