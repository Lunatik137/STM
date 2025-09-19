using BSS;
using BSSA.Common.Data;
using STM.Application.Common.Repositories;
using STM.Domain.Entities;
using STM.Infrastructure.Repositories.Common;

namespace STM.Infrastructure.Repositories;

public class OtpRepository(DBMA dbm) : BaseRepository(dbm), IOtpRepository
{
    public string GetByEmail(string email, out Otp? otp)
    {
        return DBM_RO.GetOne("usp_Otp_GetByEmail", new { Email = email }, out otp);
    }

    public string Upsert(Otp otp)
    {
        return DBM.BulkMerge(new[] { otp }.ToDataTable(), "otp");
    }

}
