using AutoMapper;
using DomainLayer.Models.OrderModule;
using Shared.DataTransferObject;
using Shared.DataTransferObject.IdentityDtos;
using Shared.DataTransferObject.OrderDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.ProductProfile
{
    public class OrderProfile:Profile
    {
      public  OrderProfile()
        {
            CreateMap<AddressDto,OrderAddress>().ReverseMap();
            CreateMap<Order, OrderToReturnDto>()
                .ForMember(d => d.DeliveryMethod, o => o.MapFrom(s => s.DeliveryMethod.ShortName));


            CreateMap<OrderItem, OrderItemDto>()
                .ForMember(d => d.ProductName, o => o.MapFrom(s => s.Product.ProductName))
                .ForMember(d => d.PictureUrl, o => o.MapFrom<OrderItemUrlResolver>());


            CreateMap<DeliveryMethod, DeliveryMethodDto>();
                

        }
    }
}
