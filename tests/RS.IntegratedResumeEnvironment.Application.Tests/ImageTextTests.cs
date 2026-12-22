using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using ProQualEx.TextUtils;
using RS.IntegratedResumeEnvironment.Application.Features.Content;
using RS.IntegratedResumeEnvironment.Application.FileTypes;
using RS.IntegratedResumeEnvironment.Domain.Common;
using Xunit;

namespace RS.IntegratedResumeEnvironment.Application.Tests;

/// <summary>
/// Tests of image files shown as ASCII art.
/// </summary>
public sealed class ImageTextTests
{
    private const string _pixel = "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8/5+hHgAHggJ/PchI7wAAAABJRU5ErkJggg==";

    /// <summary>
    /// Image extensions are recognised whatever their case; text formats are not.
    /// </summary>
    /// <param name="fileName">The file name.</param>
    /// <param name="expected">Whether the file is an image.</param>
    [Theory]
    [InlineData("favicon.ico", true)]
    [InlineData("profile.JPG", true)]
    [InlineData("photo.jpeg", true)]
    [InlineData("shot.png", true)]
    [InlineData("anim.gif", true)]
    [InlineData("old.bmp", true)]
    [InlineData("new.webp", true)]
    [InlineData("logo.svg", false)]
    [InlineData("Main.cs", false)]
    [InlineData("png", false)]
    public void IsImageRecognisesRasterExtensions(string fileName, bool expected)
    {
        FileTypeTable.IsImage(fileName).Should().Be(expected);
    }

    /// <summary>
    /// The stored Base64 lines are joined and rendered with the requested width and polarity.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task GetFileTextRendersImageWithRequestedOptionsAsync()
    {
        ITextUtils textUtils = Substitute.For<ITextUtils>();
        textUtils.RenderASCII("abcd", Arg.Is<AsciiRenderOptions>(static options => options.Columns == 40 && options.Invert)).Returns(["@@", ".."]);

        Result<FileText, Error> result = await SendAsync(new GetFileTextQuery("a.png", ["ab", "cd"], 40, Invert: true), services => services.AddSingleton(textUtils)).ConfigureAwait(true);

        result.Value.Lines.Should().Equal("@@", "..");
        result.Value.Language.Should().Be(FileTypeTable.PlainText);
    }

    /// <summary>
    /// A width outside the renderer limits is brought within them.
    /// </summary>
    /// <param name="requested">The requested width.</param>
    /// <param name="used">The width the renderer receives.</param>
    /// <returns>The task.</returns>
    [Theory]
    [InlineData(0, 1)]
    [InlineData(5000, 2000)]
    public async Task GetFileTextClampsImageWidthAsync(int requested, int used)
    {
        ITextUtils textUtils = Substitute.For<ITextUtils>();
        textUtils.RenderASCII(Arg.Any<string>(), Arg.Any<AsciiRenderOptions>()).Returns(["@"]);

        await SendAsync(new GetFileTextQuery("a.png", ["abcd"], requested), services => services.AddSingleton(textUtils)).ConfigureAwait(true);

        textUtils.Received(1).RenderASCII("abcd", Arg.Is<AsciiRenderOptions>(options => options.Columns == used));
    }

    /// <summary>
    /// A real image renders with the registered renderer.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task GetFileTextRendersRealImageAsync()
    {
        Result<FileText, Error> result = await SendAsync(new GetFileTextQuery("dot.png", [_pixel], 10)).ConfigureAwait(true);

        result.Value.Lines.Should().NotBeEmpty().And.OnlyContain(static line => line.Length <= 10);
    }

    /// <summary>
    /// Undecodable image data is an explicit failure.
    /// </summary>
    /// <param name="content">The stored content.</param>
    /// <returns>The task.</returns>
    [Theory]
    [InlineData("")]
    [InlineData("not base64 !!")]
    [InlineData("aGVsbG8gd29ybGQ=")]
    public async Task GetFileTextFailsForUndecodableImageAsync(string content)
    {
        Result<FileText, Error> result = await SendAsync(new GetFileTextQuery("broken.png", [content])).ConfigureAwait(true);

        result.IsSuccess.Should().BeFalse();
        result.Error.Code.Should().Be("Content.ImageNotDecodable");
    }

    private static async Task<Result<FileText, Error>> SendAsync(GetFileTextQuery query, Action<IServiceCollection>? configure = null)
    {
        ServiceProvider provider = TestHost.Build(configure);
        await using (provider.ConfigureAwait(false))
        {
            AsyncServiceScope scope = provider.CreateAsyncScope();
            await using (scope.ConfigureAwait(false))
            {
                return await TestHost.SenderOf(scope).SendAsync(query, CancellationToken.None).ConfigureAwait(false);
            }
        }
    }
}
