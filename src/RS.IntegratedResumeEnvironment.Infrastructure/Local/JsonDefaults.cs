using System.Text.Json;

namespace RS.IntegratedResumeEnvironment.Infrastructure.Local;

internal static class JsonDefaults
{
    public static JsonSerializerOptions Options { get; } = new(JsonSerializerDefaults.Web)
    {
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = false,
    };
}
