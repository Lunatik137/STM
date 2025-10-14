using FluentValidation;
using STM.Application.Common.Repositories;
using STM.Application.Common.Interfaces; 

namespace STM.Application.Contracts.Voucher;

public sealed record ConfirmVoucherUsageRequest(string VoucherId);

public sealed class ConfirmVoucherUsageRequestValidator
    : AbstractValidator<ConfirmVoucherUsageRequest>
{
    private readonly IVoucherRepository _voucherRepo;
    private readonly IUser _user; 

    public ConfirmVoucherUsageRequestValidator(IVoucherRepository voucherRepo, IUser user)
    {
        _voucherRepo = voucherRepo;
        _user = user;

        RuleFor(x => x.VoucherId)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().Must(s => Guid.TryParse(s, out _)).WithMessage("VoucherId không đúng định dạng GUID")
            .MustAsync(async (s, ct) =>
            {
                Guid.TryParse(s, out var id);
                var got = await _voucherRepo.GetById(id);
                return !got.IsError && got.Value is not null && !got.Value.IsDeleted;
            })
            .WithMessage("Voucher không tồn tại");

        // Kiểm tra quota/time/status dựa trên user hiện tại
        RuleFor(x => x)
    .MustAsync(async (r, ct) =>
    {
        // Lấy voucher
        Guid.TryParse(r.VoucherId, out var vid);
        var v = await _voucherRepo.GetById(vid);
        if (v.IsError || v.Value is null || v.Value.IsDeleted) return false;

        // Nếu bạn vẫn muốn chặt chẽ theo thời gian/trạng thái:
        if (v.Value.Status != "ACTIVE" || DateTime.UtcNow < v.Value.StartAt || DateTime.UtcNow > v.Value.EndAt)
            return false;

        // Lấy user hiện tại từ IUser
        if (string.IsNullOrWhiteSpace(_user?.Id) || !Guid.TryParse(_user.Id, out var uid))
            return false;

        // Chỉ kiểm tra khi quota có giá trị DƯƠNG
        if (v.Value.PerUserQuota is int puq && puq > 0)
        {
            var usedByUser = await _voucherRepo.GetVoucherUsedByUserAsync(vid, uid);
            if (usedByUser.IsError) return false;
            if (usedByUser.Value >= puq) return false;
        }

        if (v.Value.TotalQuota is int tq && tq > 0)
        {
            var usedTotal = await _voucherRepo.GetVoucherTotalUsedAsync(vid);
            if (usedTotal.IsError) return false;
            if (usedTotal.Value >= tq) return false;
        }

        return true;
    })
    .WithMessage("Vượt quá hạn mức sử dụng voucher");
    }
}
