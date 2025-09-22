using BSS;
using BSSA.Common.Data;
using STM.Application.Common.Repositories;
using STM.Application.Common.Repositories.Models;
using STM.Infrastructure.Repositories.Common;

namespace STM.Infrastructure.Repositories;

public class MailRepository(DBMA dbm) : BaseRepository(dbm), IMailRepository
{
    public string Add(MailRecord record)
    {
        return AddRange([record]);
    }

    public string AddRange(List<MailRecord> records)
    {
        return DBM.BulkMerge(records.ToDataTable(), "mail");
    }

    public string UpdateStatus(List<Guid> mailIds, MailStatus status)
    {
        return DBM.BulkMerge(mailIds.Select(id => new
        {
            Id = id,
            Status = status,
            SentAt = status == MailStatus.Sent ? DateTime.UtcNow : default
        }).ToList().ToDataTable(),
            "mail");
    }

    public string GetPending(out List<MailRecord> mails)
    {
        return DBM_RO.GetList("usp_Mail_GetPendingMails", new
        {
            Status = MailStatus.Pending,
        }, out mails);
    }
}
