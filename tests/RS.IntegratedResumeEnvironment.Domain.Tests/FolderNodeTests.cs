using FluentAssertions;
using RS.IntegratedResumeEnvironment.Domain.Content;
using Xunit;

namespace RS.IntegratedResumeEnvironment.Domain.Tests;

/// <summary>
/// Tests of <see cref="FolderNode"/>.
/// </summary>
public sealed class FolderNodeTests
{
    private static readonly FileNode Program = new("Program.cs", ["return 0;"]);

    private static readonly FolderNode Root = new(
        "App",
        [new FolderNode("src", [], [Program])],
        [new FileNode("README.md", ["# App"])]);

    /// <summary>
    /// A nested file is found by its relative path.
    /// </summary>
    [Fact]
    public void FindFileReturnsNestedFile()
    {
        Root.FindFile("src/Program.cs").Should().Be(Program);
    }

    /// <summary>
    /// Paths that do not exist return null.
    /// </summary>
    /// <param name="path">The path to look up.</param>
    [Theory]
    [InlineData("src/Missing.cs")]
    [InlineData("missing/Program.cs")]
    [InlineData("src")]
    [InlineData("")]
    public void FindFileReturnsNullWhenMissing(string path)
    {
        Root.FindFile(path).Should().BeNull();
    }
}
