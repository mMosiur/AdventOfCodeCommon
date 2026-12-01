using System.Numerics;
using AdventOfCode.Common.Numerics;

namespace AdventOfCode.Common.Tests.Numerics;

public class IntervalTests
{
    [Fact]
    public void IntervalEnumeratesAllValuesInOrder()
    {
        AssertEnumeration(
            interval: new(2, 4),
            expected: [2, 3, 4]);
    }

    [Fact]
    public void EmptyInterval_EnumeratesNoValues()
    {
        AssertEnumeration(
            interval: Interval<int>.Empty,
            expected: []);
    }

    [Fact]
    public void IntervalEndingAtIntMaxValue_EnumeratesAndTerminates()
    {
        AssertEnumeration(
            interval: new(int.MaxValue, int.MaxValue),
            expected: [int.MaxValue]);
        AssertEnumeration(
            interval: new(int.MaxValue - 1, int.MaxValue),
            expected: [int.MaxValue - 1, int.MaxValue]);
        AssertEnumeration(
            interval: new(int.MaxValue - 2, int.MaxValue),
            expected: [int.MaxValue - 2, int.MaxValue - 1, int.MaxValue]);
    }

    [Fact]
    public void IntervalStartingAtIntMinValue_EnumeratesInOrder()
    {
        AssertEnumeration(
            interval: new(int.MinValue, int.MinValue + 2),
            expected: [int.MinValue, int.MinValue + 1, int.MinValue + 2]);
    }

    [Fact]
    public void UnsignedIntervalEndingAtMaxValue_EnumeratesAndTerminates()
    {
        AssertEnumeration(
            interval: new(uint.MaxValue - 1, uint.MaxValue),
            expected: [uint.MaxValue - 1, uint.MaxValue]);
    }

    private static void AssertEnumeration<T>(Interval<T> interval, T[] expected)
        where T : unmanaged, IBinaryInteger<T>
    {
        var enumeratedInterval = interval.AsEnumerable().ToArray();
        Assert.Equal(expected, enumeratedInterval);
    }
}
