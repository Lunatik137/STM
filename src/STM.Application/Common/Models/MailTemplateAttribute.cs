using STM.Application.Common.Repositories.Models;

namespace STM.Application.Common.Models;

[AttributeUsage(AttributeTargets.Class)]
public class MailTemplateAttribute : Attribute
{
    public string TemplateName { get; }
    public MailTemplate Template { get; set; }
    public string Subject { get; set; }

    public MailTemplateAttribute(MailTemplate template, string subject)
    {
        TemplateName = template + "Mail";
        Template = template;
        Subject = subject;
    }
}