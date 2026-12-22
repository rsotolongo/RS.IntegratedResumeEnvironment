using AngleSharp.Dom;
using Bunit;
using Microsoft.AspNetCore.Components;

namespace RS.IntegratedResumeEnvironment.Components.Tests;

internal static class Dropdowns
{
    public static async Task ChooseAsync<TComponent>(this IRenderedComponent<TComponent> root, string container, string text)
        where TComponent : IComponent
    {
        await root.Find($"{container} .dropdown-toggle").ClickAsync(new()).ConfigureAwait(true);
        IElement option = root.FindAll($"{container} .dropdown-list button").Single(button => button.TextContent == text);
        await option.ClickAsync(new()).ConfigureAwait(true);
    }
}
