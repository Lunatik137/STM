using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Contracts.Cart
{
    public record UpdateCartItemRequest(
    Guid CartItemId,
    int Quantity
    );

}
