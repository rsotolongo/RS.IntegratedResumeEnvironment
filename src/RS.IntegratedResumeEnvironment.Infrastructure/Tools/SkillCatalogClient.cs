using System.Text;
using System.Xml;
using System.Xml.Linq;
using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Tools;

namespace RS.IntegratedResumeEnvironment.Infrastructure.Tools;

internal sealed class SkillCatalogClient(HttpClient client) : ISkillCatalogSource
{
    private const string _service = "Skills catalog";
    private static readonly XNamespace Catalog = "urn:rs:skills-catalog:v1";
    private static readonly XNamespace Soap = "http://schemas.xmlsoap.org/soap/envelope/";

    public async Task<Result<SkillCatalog, Error>> GetAsync(CancellationToken ct)
    {
        Result<XElement, Error> categories = await CallAsync("GetCategories", ct).ConfigureAwait(false);
        if (!categories.IsSuccess)
        {
            return categories.Error;
        }

        Result<XElement, Error> skills = await CallAsync("GetSkills", ct).ConfigureAwait(false);
        return skills.IsSuccess ? Build(categories.Value, skills.Value) : skills.Error;
    }

    private static Result<SkillCatalog, Error> Build(XElement categories, XElement skills)
    {
        List<string> names = [.. categories.Descendants(Catalog + "category").Select(static category => Text(category, "name"))];
        List<SkillEntry> entries = [.. skills.Descendants(Catalog + "skill").Select(static skill => new SkillEntry(Text(skill, "name"), Text(skill, "category")))];
        bool incomplete = names.Contains(string.Empty) || entries.Exists(static entry => entry.Name.Length is 0 || entry.Category.Length is 0);
        return incomplete ? ToolErrors.ServiceFailed(_service, "the catalog returned an incomplete entry.") : new SkillCatalog(names, entries);
    }

    private static string Text(XElement parent, string name)
    {
        return parent.Element(Catalog + name)?.Value.Trim() ?? string.Empty;
    }

    private static XDocument Envelope(string operation)
    {
        return new XDocument(new XElement(Soap + "Envelope", new XElement(Soap + "Body", new XElement(Catalog + operation + "Request"))));
    }

    private static Result<XElement, Error> Payload(string xml, string operation)
    {
        XElement? payload = ReadPayload(xml, operation);
        return payload is { } found ? found : ToolErrors.ServiceFailed(_service, "the catalog returned an unexpected SOAP response.");
    }

    private static XElement? ReadPayload(string xml, string operation)
    {
        try
        {
            return XDocument.Parse(xml).Root?.Element(Soap + "Body")?.Elements().FirstOrDefault(element => element.Name == Catalog + operation + "Response");
        }
        catch (XmlException)
        {
            return null;
        }
    }

    private async Task<Result<XElement, Error>> CallAsync(string operation, CancellationToken ct)
    {
        using StringContent content = new(Envelope(operation).ToString(SaveOptions.DisableFormatting), Encoding.UTF8, "text/xml");
        Result<string, Error> reply = await ToolHttp.PostAsync(client, _service, new Uri("ws", UriKind.Relative), content, ct).ConfigureAwait(false);
        return reply.IsSuccess ? Payload(reply.Value, operation) : reply.Error;
    }
}
