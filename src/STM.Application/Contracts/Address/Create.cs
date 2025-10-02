using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Contracts.Address;

public sealed record CreateAddressRequest(
    string ShippingName,
    string Phone,
    string Address,
    string? Ward,
    string? District,
    string? Province,
    string? Country,
    int Status,    
    int Type       
);
