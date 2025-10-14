using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Domain.Entities
{
    public class UserLike : AuditableEntity<Guid>
    {
        public Guid UserID { get; set; }
        public Guid ProductCommentID { get; set; }
    }
}
