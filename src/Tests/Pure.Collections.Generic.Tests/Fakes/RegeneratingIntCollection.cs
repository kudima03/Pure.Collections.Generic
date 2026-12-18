using System.Collections;
using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Number;

namespace Pure.Collections.Generic.Tests.Fakes;

internal sealed class RegeneratingIntCollection(int count) : IEnumerable<INumber<int>>
{
    private readonly int _count = count;

    public int EnumerationCount { get; private set; }

    public IEnumerator<INumber<int>> GetEnumerator()
    {
        int start = EnumerationCount * _count;
        EnumerationCount++;
        return Enumerable
            .Range(start, _count)
            .Select(INumber<int> (x) => new Int(x))
            .GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
