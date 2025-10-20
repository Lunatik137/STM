using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Domain.Entities
{
    public class Cart : AuditableEntity<Guid>
    {
        public Cart()
        {
            Id = Guid.CreateVersion7();
            CartItems = new List<CartItem>();
        }
        public Guid? UserId { get; set; }
        public string? SessionId { get; set; }

        [NotMapped]
        public List<CartItem> CartItems { get; set; }

    }

    public class CartItem : AuditableEntity<Guid>
    {
        public CartItem()
        {
            Id = Guid.CreateVersion7();
        }
        public Guid CartId { get; set; }
        public Guid ProductId { get; set; }

        public int Quantity { get; set; } = 1;
        public decimal UnitPrice { get; set; }
    }

    public class CartItemRespone : AuditableEntity<Guid>
    {
        public CartItemRespone()
        {
            Id = Guid.CreateVersion7();
        }
        public Guid CartId { get; set; }
        public Guid ProductId { get; set; }

        public string Name { get; set; } = string.Empty;
        public string? Thumbnail { get; set; }

        public int Quantity { get; set; } = 1;
        public decimal UnitPrice { get; set; }
    }
}
