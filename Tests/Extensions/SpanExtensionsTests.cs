using AdventOfCode.Common.SpanExtensions;

namespace AdventOfCode.Common.Tests.Extensions;

public class SpanSplitExtensionsTests
{
    [Fact]
    public void SplitWithSingleSeparator_ReturnsExpectedPartsUsingForeach()
    {
        ReadOnlySpan<char> input = "a,b,c";
        char separator = ',';
        string[] expectedParts = ["a", "b", "c"];

        int index = 0;
        foreach (ReadOnlySpan<char> part in input.SplitAsSpans(separator))
        {
            Assert.Equal(expectedParts[index], part.ToString());
            index++;
        }

        Assert.Equal(expectedParts.Length, index); // Ensure all parts were iterated
    }

    [Fact]
    public void SplitWithSpanSeparator_ReturnsExpectedPartsUsingForeach()
    {
        ReadOnlySpan<char> input = "a--b--c";
        ReadOnlySpan<char> separator = "--";
        string[] expectedParts = ["a", "b", "c"];

        int index = 0;
        foreach (ReadOnlySpan<char> part in input.SplitAsSpans(separator))
        {
            Assert.Equal(expectedParts[index], part.ToString());
            index++;
        }

        Assert.Equal(expectedParts.Length, index); // Ensure all parts were iterated
    }

    [Fact]
    public void SplitWithEmptySpanSeparator_YieldsSourceOnceAndCanBeReset()
    {
        ReadOnlySpan<char> input = "a--b--c";
        ReadOnlySpan<char> separator = "";
        SpanSplit<char> split = input.SplitAsSpans(separator);
        SpanSplit<char>.Enumerator enumerator = split.GetEnumerator();

        Assert.True(enumerator.MoveNext());
        Assert.Equal(input.ToString(), enumerator.Current.ToString());
        Assert.False(enumerator.MoveNext());

        enumerator.Reset();

        Assert.True(enumerator.MoveNext());
        Assert.Equal(input.ToString(), enumerator.Current.ToString());
        Assert.False(enumerator.MoveNext());
    }

    [Fact]
    public void SplitEmptyInputWithEmptySpanSeparator_YieldsOneEmptyPart()
    {
        ReadOnlySpan<char> input = "";
        ReadOnlySpan<char> separator = "";
        SpanSplit<char>.Enumerator enumerator = input.SplitAsSpans(separator).GetEnumerator();

        Assert.True(enumerator.MoveNext());
        Assert.Equal(string.Empty, enumerator.Current.ToString());
        Assert.False(enumerator.MoveNext());
    }
}
