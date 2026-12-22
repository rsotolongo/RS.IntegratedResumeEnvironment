using Bunit;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using RS.IntegratedResumeEnvironment.Components.Platform;
using RS.IntegratedResumeEnvironment.Components.Screens;
using Xunit;

namespace RS.IntegratedResumeEnvironment.Components.Tests;

/// <summary>
/// Tests of the modal dialog.
/// </summary>
public sealed class ModalDialogTests
{
    /// <summary>
    /// A real browser rejects attribute names left over from directives that did not compile.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task RenderDialogHasOnlyValidAttributeNamesAsync()
    {
        BunitContext context = Fixture.Create();
        await using (context.ConfigureAwait(true))
        {
            IRenderedComponent<ModalDialog> dialog = context.Render<ModalDialog>(static parameters => parameters.Add(static d => d.Title, "T").Add(static d => d.Message, "M"));

            dialog.Find("dialog").Attributes.Select(static attribute => attribute.Name).Should().NotContain(static name => name.StartsWith('@'));
        }
    }

    /// <summary>
    /// Back closes an open dialog.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task TryGoBackOpenDialogClosesItAsync()
    {
        BunitContext context = Fixture.Create();
        await using (context.ConfigureAwait(true))
        {
            int closed = 0;
            IRenderedComponent<ModalDialog> dialog = context.Render<ModalDialog>(parameters => parameters
                .Add(static d => d.Title, "T")
                .Add(static d => d.Message, "M")
                .Add(static d => d.OnClose, () => closed++));

            await dialog.InvokeAsync(() => context.Services.GetRequiredService<BackNavigation>().TryGoBack()).ConfigureAwait(true);

            closed.Should().Be(1);
        }
    }
}
