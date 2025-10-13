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
            // ======================
            // CUSTOMER SIDE (Người mua)
            // ======================
            CreateMap<Order, OrderCustomerVm>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.ShopId, opt => opt.MapFrom(src => src.ShopId))
                .ForMember(dest => dest.ShopName, opt => opt.MapFrom(src => src.ShopName))
                .ForMember(dest => dest.OrderStatusName, opt => opt.MapFrom(src => src.OrderStatusName))
                .ForMember(dest => dest.ShippingStatus, opt => opt.MapFrom(src => src.ShippingStatus))
                .ForMember(dest => dest.TotalAmount, opt => opt.MapFrom(src => src.TotalAmount))
                .ForMember(dest => dest.ItemCount, opt => opt.MapFrom(src => src.OrderItems.Count))
                .ForMember(dest => dest.UnitCount, opt => opt.MapFrom(src => src.UnitCount))
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.OrderItems));


            // ======================
            // SELLER SIDE (Người bán)
            // ======================
            CreateMap<Order, OrderSellerVm>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.CustomerId, opt => opt.MapFrom(src => src.CustomerId))
                .ForMember(dest => dest.UserNameCustomer, opt => opt.MapFrom(src => src.UserNameCustomer))
                .ForMember(dest => dest.OrderCode, opt => opt.MapFrom(src => src.OrderCode))
                .ForMember(dest => dest.ShippingStatus, opt => opt.MapFrom(src => src.ShippingStatus))
                .ForMember(dest => dest.DeliveryAddress, opt => opt.MapFrom(src => src.DeliveryAddress))
                .ForMember(dest => dest.PaymentStatus, opt => opt.MapFrom(src => src.PaymentStatus))
                .ForMember(dest => dest.ItemCount, opt => opt.MapFrom(src => src.OrderItems.Count))
                .ForMember(dest => dest.UnitCount, opt => opt.MapFrom(src => src.UnitCount))
                .ForMember(dest => dest.TotalAmount, opt => opt.MapFrom(src => src.TotalAmount))
                .ForMember(dest => dest.ShippingServiceName, opt => opt.MapFrom(src => src.ShippingServiceName))
                .ForMember(dest => dest.CarrierName, opt => opt.MapFrom(src => src.CarrierName))
                .ForMember(dest => dest.TrackingNumber, opt => opt.MapFrom(src => src.TrackingNumber))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.OrderItems));


            // ======================
            // Order Item mapping (shared)
            // ======================
            CreateMap<OrderItem, OrderItemCustomerVm>()
               .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
               .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.ProductId))
               .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.ProductName))
               .ForMember(dest => dest.ProductImageUrl, opt => opt.MapFrom(src => src.ProductImageUrl))
               .ForMember(dest => dest.UnitPrice, opt => opt.MapFrom(src => src.UnitPrice))
               .ForMember(dest => dest.Quantity, opt => opt.MapFrom(src => src.Quantity))
               .ForMember(dest => dest.TotalPrice, opt => opt.MapFrom(src => src.TotalPrice))
               .ForMember(dest => dest.DiscountAmount, opt => opt.MapFrom(src => src.DiscountAmount))
               .ForMember(dest => dest.FinalPrice, opt => opt.MapFrom(src => src.FinalPrice));


        }
    }
}
