using STM.Application.Common.Repositories.Models;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace STM.Application.Common.Models;

public static class MailModelExtensions
{
    private static readonly JsonSerializerOptions JsonSerializerOptions = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public static MailRecord ToMailRecord<T>(this T model, string to, string? from = null)
    {
        var attr = typeof(T)
            .GetCustomAttributes(typeof(MailTemplateAttribute), true)
            .FirstOrDefault() as MailTemplateAttribute;

        if (attr == null)
            throw new InvalidOperationException($"Missing MailTemplateAttribute on type {typeof(T).Name}");

        return new MailRecord
        {
            To = to,
            Subject = attr.Subject,
            Body = JsonSerializer.Serialize(model, JsonSerializerOptions),
            Template = attr.Template
        };
    }
}