using STM.Application.Common.Repositories.Models;

namespace STM.Application.Common.Repositories;

public interface IMailRepository
{
    string Add(MailRecord record);
    string AddRange(List<MailRecord> records);
    string GetPending(out List<MailRecord> mails);
    string UpdateStatus(List<Guid> mailIds, MailStatus status);
}