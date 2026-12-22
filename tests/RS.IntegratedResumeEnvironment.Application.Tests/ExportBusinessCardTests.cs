using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using RS.IntegratedResumeEnvironment.Application.Features.Bio;
using RS.IntegratedResumeEnvironment.Application.Features.Export;
using RS.IntegratedResumeEnvironment.Domain.Common;
using Xunit;

namespace RS.IntegratedResumeEnvironment.Application.Tests;

/// <summary>
/// Tests of the business card download command.
/// </summary>
public sealed class ExportBusinessCardTests
{
    private static readonly BusinessCard Card = new("Ada Lovelace", "Mathematician", Phone: null, "ada@example.test", Website: null);

    /// <summary>
    /// The download is written under its fixed name.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task ExportBusinessCardVcfWritesNamedFileAsync()
    {
        DirectoryInfo temporary = Directory.CreateTempSubdirectory();
        try
        {
            Result<string, Error> result = await SendAsync(new ExportBusinessCardCommand(Card, "vcf", temporary.FullName)).ConfigureAwait(true);

            result.Value.Should().Be(Path.Combine(temporary.FullName, "Ricardo-Sotolongo-business-card.vcf"));
            File.Exists(result.Value).Should().BeTrue();
        }
        finally
        {
            temporary.Delete(recursive: true);
        }
    }

    /// <summary>
    /// Invalid input is rejected before anything is written.
    /// </summary>
    /// <param name="format">The requested format.</param>
    /// <param name="directory">The target directory.</param>
    /// <param name="member">The rejected member.</param>
    /// <returns>The task.</returns>
    [Theory]
    [InlineData("gif", "downloads", "Format")]
    [InlineData("vcf", "", "Directory")]
    public async Task ExportBusinessCardInvalidInputFailsAsync(string format, string directory, string member)
    {
        Result<string, Error> result = await SendAsync(new ExportBusinessCardCommand(Card, format, directory)).ConfigureAwait(true);

        result.Error.Should().BeOfType<InvalidRequestError>().Which.Errors.Should().ContainKey(member);
    }

    private static async Task<Result<string, Error>> SendAsync(ExportBusinessCardCommand command)
    {
        ServiceProvider provider = TestHost.Build();
        await using (provider.ConfigureAwait(true))
        {
            AsyncServiceScope scope = provider.CreateAsyncScope();
            await using (scope.ConfigureAwait(true))
            {
                return await TestHost.SenderOf(scope).SendAsync(command, CancellationToken.None).ConfigureAwait(true);
            }
        }
    }
}
