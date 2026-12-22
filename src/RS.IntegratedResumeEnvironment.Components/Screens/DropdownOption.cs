namespace RS.IntegratedResumeEnvironment.Components.Screens;

/// <summary>
/// One choice of a <see cref="Dropdown"/>.
/// </summary>
/// <param name="Value">The value reported when it is chosen.</param>
/// <param name="Text">The text shown.</param>
public sealed record DropdownOption(string Value, string Text);
