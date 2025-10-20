using AutoMapper;
using STM.Application.Contracts.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Common.Mappings
{
    public class OrderMappingProfile : Profile
    {
        public OrderMappingProfile()
        {
            CreateMap<Order, OrderCustomerVm>()
                .ForMember(dest => dest.ItemCount, opt => opt.MapFrom(src => src.OrderItems.Count))
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.OrderItems));

            CreateMap<Order, OrderSellerVm>()     
                .ForMember(dest => dest.ItemCount, opt => opt.MapFrom(src => src.OrderItems.Count))    
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.OrderItems));
           

            CreateMap<OrderItem, OrderItemCustomerVm>();

            CreateMap<OrderDetailVm, BuyerOrderDetailVm>();
            CreateMap<OrderDetailVm, SellerOrderDetailVm>();

        }
    }
}
