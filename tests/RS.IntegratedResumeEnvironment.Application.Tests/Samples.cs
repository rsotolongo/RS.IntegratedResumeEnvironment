using System.Text.Json;
using RS.IntegratedResumeEnvironment.Domain.Profiles;
using RS.IntegratedResumeEnvironment.Domain.Terminal;

namespace RS.IntegratedResumeEnvironment.Application.Tests;

internal static class Samples
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = false,
    };

    public static ApplicationScript Script { get; } = new(
        "Demo",
        "Demo app",
        [
            new CommandScript("npm install", "Install packages.", [Line("added 1 package")], OpensResultScreen: false, IsDefault: false),
            new CommandScript("npm run dev", "Start the app.", [Line("ready")], OpensResultScreen: true, IsDefault: false),
            new CommandScript("npm test", "Run the tests.", [Line("ok")], OpensResultScreen: false, IsDefault: true),
        ]);

    public static ApplicationScript WithoutRunnable { get; } = new(
        "Demo",
        "Demo app",
        [new CommandScript("npm install", "Install packages.", [], OpensResultScreen: false, IsDefault: false)]);

    public static async Task<Profile> LoadProfileAsync()
    {
        string json = await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "data", "profileResponse.en.json"), CancellationToken.None).ConfigureAwait(true);
        return JsonSerializer.Deserialize<Profile>(json, JsonOptions)!;
    }

    private static OutputLine Line(string text)
    {
        return new OutputLine([new OutputSpan(text, Color: null, Background: null, Bold: false, Dim: false)]);
    }
}
