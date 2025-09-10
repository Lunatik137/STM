using MimeKit;
using STM.Application.Common.Models;
using STM.Application.Common.Repositories.Models;
using System.Reflection;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace STM.Infrastructure.Mail;

public interface IMailBodyBuilder
{
    MimeEntity BuildBody(MailTemplate template, string data);
}

public class MailBodyBuilder : IMailBodyBuilder
{
    private static readonly JsonSerializerOptions JsonSerializerOptions = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private readonly Dictionary<MailTemplate, Action<BodyBuilder, string>> _bodyBuilders = new()
    {
        { MailTemplate.ResetPassword, CreateGenericBuilder<ResetPasswordMailModel>() },
        { MailTemplate.Otp, CreateGenericBuilder<OtpMailModel>() }
    };

    public MimeEntity BuildBody(MailTemplate template, string jsonData)
    {
        if (!_bodyBuilders.TryGetValue(template, out var builder))
            throw new NotSupportedException($"Unsupported mail template: {template}");

        var bodyBuilder = new BodyBuilder();
        builder(bodyBuilder, jsonData);

        return bodyBuilder.ToMessageBody();
    }

    private static Action<BodyBuilder, string> CreateBuilder<TModel>(Action<BodyBuilder, TModel> construct)
    {
        return (builder, body) =>
        {
            var model = JsonSerializer.Deserialize<TModel>(body, JsonSerializerOptions)!;
            construct(builder, model);
        };
    }

    private static Action<BodyBuilder, string> CreateGenericBuilder<TModel>()
    {
        return (builder, body) =>
        {
            var model = JsonSerializer.Deserialize<TModel>(body, JsonSerializerOptions)!;
            ConstructGenericMail(builder, model);
        };
    }

    private static void ConstructGenericMail<TModel>(BodyBuilder builder, TModel model)
    {
        var templateAttr = typeof(TModel).GetCustomAttribute<MailTemplateAttribute>();
        if (templateAttr == null)
            throw new InvalidOperationException($"Missing MailTemplateAttribute on {typeof(TModel).Name}");

        builder.HtmlBody = MailTemplateService.RenderTemplate(templateAttr.TemplateName, model);
    }
}
