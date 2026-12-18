using System.Text.Json;
using RS.IntegratedResumeEnvironment.Application.Features.Bio;

namespace RS.IntegratedResumeEnvironment.Application.Features.Export;

internal static class BioJsonWriter
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = false,
    };

    public static string Write(BioDocument document)
    {
        return JsonSerializer.Serialize(document, Options);
    }
}
