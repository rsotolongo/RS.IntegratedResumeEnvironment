using System.Text;
using FluentAssertions;
using RS.IntegratedResumeEnvironment.Components.Platform;
using Xunit;

namespace RS.IntegratedResumeEnvironment.Components.Tests;

/// <summary>
/// Tests of copying the bundled data to app storage.
/// </summary>
public sealed class BundledDataTests : IDisposable
{
    private static readonly string[] Names =
    [
        "contentResponse.json",
        "profileResponse.en.json",
        "profileResponse.es.json",
        "repositoriesResponse.json",
        "terminalCommands.json",
    ];

    private readonly DirectoryInfo _temporary = Directory.CreateTempSubdirectory();
    private readonly List<string> _opened = [];

    /// <summary>
    /// The first start copies every file.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task InstallEmptyCopiesFiveFilesAsync()
    {
        await InstallAsync("1").ConfigureAwait(true);

        _opened.Should().BeEquivalentTo(Names.Select(static name => "data/" + name));
        Names.Should().OnlyContain(name => File.Exists(Path.Combine(_temporary.FullName, name)));
    }

    /// <summary>
    /// The same version is not copied again.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task InstallSameVersionDoesNotCopyAsync()
    {
        await InstallAsync("1").ConfigureAwait(true);
        _opened.Clear();

        await InstallAsync("1").ConfigureAwait(true);

        _opened.Should().BeEmpty();
    }

    /// <summary>
    /// An update replaces the files.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task InstallNewVersionOverwritesAsync()
    {
        await InstallAsync("1").ConfigureAwait(true);

        await InstallAsync("2").ConfigureAwait(true);

        string copied = await File.ReadAllTextAsync(Path.Combine(_temporary.FullName, Names[0]), CancellationToken.None).ConfigureAwait(true);
        copied.Should().Be("2");
    }

    /// <summary>
    /// A copy that stopped half way is done again.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task InstallInterruptedCopyRetriesNextTimeAsync()
    {
        Func<Task> broken = () => BundledData.InstallAsync(
            name => name.EndsWith(Names[2], StringComparison.Ordinal) ? throw new IOException("full") : OpenAsync(name, "1"),
            _temporary.FullName,
            "1",
            CancellationToken.None);
        await broken.Should().ThrowAsync<IOException>().ConfigureAwait(true);
        _opened.Clear();

        await InstallAsync("1").ConfigureAwait(true);

        _opened.Should().HaveCount(Names.Length);
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _temporary.Delete(recursive: true);
    }

    private Task InstallAsync(string version)
    {
        return BundledData.InstallAsync(name => OpenAsync(name, version), _temporary.FullName, version, CancellationToken.None);
    }

    private Task<Stream> OpenAsync(string name, string content)
    {
        _opened.Add(name);
        return Task.FromResult<Stream>(new MemoryStream(Encoding.UTF8.GetBytes(content)));
    }
}
