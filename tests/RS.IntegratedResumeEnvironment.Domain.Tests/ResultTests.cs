using FluentAssertions;
using RS.IntegratedResumeEnvironment.Domain.Common;
using Xunit;

namespace RS.IntegratedResumeEnvironment.Domain.Tests;

/// <summary>
/// Tests of <see cref="Result{TValue, TError}"/>.
/// </summary>
public sealed class ResultTests
{
    private static readonly Error Sample = new("Sample.Failed", "It failed.", ErrorType.Failure);

    /// <summary>
    /// A successful result exposes its value.
    /// </summary>
    [Fact]
    public void SuccessExposesValue()
    {
        var result = Result<int, Error>.Success(42);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(42);
    }

    /// <summary>
    /// A failed result exposes its error.
    /// </summary>
    [Fact]
    public void FailureExposesError()
    {
        Result<int, Error> result = Sample;

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(Sample);
    }

    /// <summary>
    /// Reading the value of a failed result throws.
    /// </summary>
    [Fact]
    public void ValueOnFailureThrows()
    {
        Result<int, Error> result = Sample;

        Func<int> read = () => result.Value;

        read.Should().Throw<InvalidOperationException>();
    }

    /// <summary>
    /// Reading the error of a successful result throws.
    /// </summary>
    [Fact]
    public void ErrorOnSuccessThrows()
    {
        Result<int, Error> result = 1;

        Func<Error> read = () => result.Error;

        read.Should().Throw<InvalidOperationException>();
    }
}
