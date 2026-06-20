using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServicesAbstraction;
using Shared.DataTransferObject;
using Shared.DataTransferObject.OrderDtos;
using System.Security.Claims;

namespace Presentation
{
    [ApiController]
    [Route("api/[Controller]")]
    public class OrdersController:ControllerBase
    {
        private readonly IServiceManager _serviceManager;

        public OrdersController(IServiceManager serviceManager)
        {
            this._serviceManager = serviceManager;
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<OrderToReturnDto>> CreateOrder(OrderDto order)
        {
            var email=User.FindFirstValue(ClaimTypes.Email);

            var result= await _serviceManager.orderService().CreateOrder(order, email!);
            return Ok(result);
        }
        [HttpGet("DeliveryMethod")]
        public async Task<ActionResult<IEnumerable<DeliveryMethodDto>>> GetDeliveryMethods()
        {
            var DeliveryMethod=await _serviceManager.orderService().GetDeliveryMethods();
            return Ok(DeliveryMethod);
        }
        [Authorize]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderToReturnDto>>> GetOrders()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);

            var order =await _serviceManager.orderService().GetOrders(email!);
            return Ok(order);

        }
        [Authorize]
        [HttpGet("{Id:guid}")]
        public async Task<ActionResult<IEnumerable<OrderToReturnDto>>> GetOrderById(Guid Id)
        {

            var order =await _serviceManager.orderService().GetOrderById(Id);
            return Ok(order);
        }
    }
}
