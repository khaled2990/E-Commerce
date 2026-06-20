using Shared.DataTransferObject.IdentityDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DataTransferObject.OrderDtos
{
    public class OrderToReturnDto
    {
        public string UserEmail { get; set; } = default!;
        public AddressDto Address { get; set; } = default!;
        public string DeliveryMethod { get; set; } = default!;
        public ICollection<OrderItemDto> Items { get; set; } = [];
        public decimal SubTotal { get; set; }

        public DateTimeOffset OrderTime { get; set; } = default!;

        public string OrderStatus { get; set; }= default!;


        public decimal Total { get; set; }
    }
}
