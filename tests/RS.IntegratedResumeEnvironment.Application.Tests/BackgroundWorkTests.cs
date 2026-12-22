using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using RS.IntegratedResumeEnvironment.Application.Ui;
using Xunit;

namespace RS.IntegratedResumeEnvironment.Application.Tests;

/// <summary>
/// Tests of the background work tracker.
/// </summary>
public sealed class BackgroundWorkTests
{
    /// <summary>
    /// The program and then the host dispose the same instance on exit.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task DisposeAsyncCalledTwiceDoesNotThrowAsync()
    {
        BackgroundWork work = new(NullLogger<BackgroundWork>.Instance);
        await work.DisposeAsync().ConfigureAwait(true);

        Func<Task> again = async () => await work.DisposeAsync().ConfigureAwait(false);

        await again.Should().NotThrowAsync().ConfigureAwait(true);
    }
}
