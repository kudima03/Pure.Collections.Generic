using System.Collections;
using System.Collections.Frozen;
using System.Diagnostics.CodeAnalysis;
using Pure.HashCodes.Abstractions;

namespace Pure.Collections.Generic;

public sealed record OrderedDictionary<TSource, TKey, TValue>
    : IReadOnlyDictionary<TKey, TValue>
    where TKey : notnull
{
    private readonly Lazy<(
        IReadOnlyDictionary<TKey, TValue> Dictionary,
        IReadOnlyCollection<KeyValuePair<TKey, TValue>> Pairs
    )> _lazySnapshot;

    public OrderedDictionary(
        IEnumerable<TSource> source,
        Func<TSource, TKey> keySelector,
        Func<TSource, TValue> valueSelector,
        Func<TKey, IDeterminedHash> determinedHashFactory
    )
        : this(
            source,
            keySelector,
            valueSelector,
            new EqualityComparerByDeterminedHash<TKey>(determinedHashFactory)
        )
    { }

    private OrderedDictionary(
        IEnumerable<TSource> source,
        Func<TSource, TKey> keySelector,
        Func<TSource, TValue> valueSelector,
        IEqualityComparer<TKey> comparer
    )
    {
        _lazySnapshot = new Lazy<(
            IReadOnlyDictionary<TKey, TValue>,
            IReadOnlyCollection<KeyValuePair<TKey, TValue>>
        )>(() =>
        {
            KeyValuePair<TKey, TValue>[] pairs =
            [
                .. source.Select(x => new KeyValuePair<TKey, TValue>(
                    keySelector(x),
                    valueSelector(x)
                )),
            ];

            FrozenDictionary<TKey, TValue> dictionary = pairs.ToFrozenDictionary(
                comparer
            );

            return dictionary.Count == pairs.Length
                ? (dictionary, pairs)
                : throw new ArgumentException("Source contains duplicate keys.");
        });
    }

    private IReadOnlyDictionary<TKey, TValue> InnerDict => _lazySnapshot.Value.Dictionary;

    private IReadOnlyCollection<KeyValuePair<TKey, TValue>> InnerCollection =>
        _lazySnapshot.Value.Pairs;

    public int Count => InnerDict.Count;

    public IEnumerable<TKey> Keys => InnerCollection.Select(x => x.Key);

    public IEnumerable<TValue> Values => InnerCollection.Select(x => x.Value);

    public bool ContainsKey(TKey key)
    {
        return InnerDict.ContainsKey(key);
    }

    public bool TryGetValue(TKey key, [MaybeNullWhen(false)] out TValue value)
    {
        return InnerDict.TryGetValue(key, out value);
    }

    public TValue this[TKey key] =>
        InnerDict.TryGetValue(key, out TValue? value)
            ? value
            : throw new KeyNotFoundException(
                "The given key was not present in the dictionary."
            );

    public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
    {
        return InnerCollection.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public bool Equals(OrderedDictionary<TSource, TKey, TValue>? other)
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
