using DomainLayer.Models.OrderModule;
using Shared.DataTransferObject;
using Shared.DataTransferObject.OrderDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesAbstraction
{
    public interface IOrderService
    {

        Task<OrderToReturnDto> CreateOrder(OrderDto order, string Email);

        Task<IEnumerable<DeliveryMethodDto>> GetDeliveryMethods();
        Task<IEnumerable<OrderToReturnDto>> GetOrders(string Email);
        Task<OrderToReturnDto> GetOrderById(Guid Id);


    }
}
 