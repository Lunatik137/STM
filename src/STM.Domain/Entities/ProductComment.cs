using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Domain.Entities
{
    public sealed class ProductComment : AuditableEntity<Guid>
    {
        public ProductComment()
        {
            Id = Guid.NewGuid();
        }
        public Guid Product_Id { get; set; }
        public Guid User_Id { get; set; }
        public string Content { get; set; } = null!;
        public int Rating { get; set; }
        //public string? Reply { get; set; }
        //public DateTime? Reply_At { get; set; }
        //public string? Reply_By { get; set; }
        public int NumberLike { get; set; } = 0;

        public bool IsLike { get; set; } = false;
        public bool IsDeleted { get; set; }

        public int Level { get; set; }

        public Guid? ParentId { get; set; }
    }
}
