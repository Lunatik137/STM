using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Domain.Entities
{
    public sealed class Shop : AuditableEntity<Guid>
    {
        public Shop()
        {
            Id = Guid.CreateVersion7();
        }

        public Guid UserId { get; set; }
        public string ShopName { get; set; } = null!;
        public string? LogoUrl { get; set; }
        public string? Description { get; set; }
        public Guid? AddressId { get; set; }

        // Thông tin Thuế
        public string? BusinessType { get; set; }
        public string? BusinessName { get; set; }
        public string? BusinessAddress { get; set; }
        public string? EmailForInvoice { get; set; }
        public string? TaxCode { get; set; }
        public string? LicenseFileUrl { get; set; }

        // Thông tin Định danh
        public string? Nationality { get; set; }
        public string? IdentityType { get; set; }
        public string? IdentityNumber { get; set; }
        public string? FullName { get; set; }
        public string? IdentityImageUrl { get; set; }
        public string? FaceRecognitionUrl { get; set; }

        // Trạng thái hoàn tất các bước tạo shop
        public int StepCompleted { get; set; } = 0;  // 0: chưa bắt đầu → 5: hoàn tất
        public string ApprovalStatus { get; set; } = "Draft";
        public string? ApprovalNote { get; set; }
        public bool IsDeleted { get; set; } = false;
        public bool IsActive { get; set; } = true;

        public int FollowerCount { get; set; } = 0;
        public bool IsFollow { get; set; } = false;
    }
}
