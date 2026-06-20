using AutoMapper;
using DomainLayer.Contracts;
using DomainLayer.Models;
using DomainLayer.Models.IdentityModule;
using DomainLayer.Models.OrderModule;
using Services.Specifications;
using ServicesAbstraction;
using Shared.DataTransferObject;
using Shared.DataTransferObject.IdentityDtos;
using Shared.DataTransferObject.OrderDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class OrderService : IOrderService
    {
        private readonly IMapper _mapper;
        private readonly IBasketRepository _basketRepository;
        private readonly IUnitOfWork _unitOfWork;

        public OrderService(IMapper mapper,IBasketRepository basketRepository, IUnitOfWork unitOfWork)
        {
            _mapper = mapper;
            _basketRepository = basketRepository;
            this._unitOfWork = unitOfWork;
        }
        public async Task<OrderToReturnDto> CreateOrder(OrderDto order, string Email)
        {


            var address = _mapper.Map<AddressDto,OrderAddress>(order.Address);

            var Basket =await _basketRepository.GetBasketAsync(order.BasketId) ?? throw new NotImplementedException();
            
            List<OrderItem> Items = new List<OrderItem>();
            var product = _unitOfWork.Repository<Product, int>();
            foreach (var item in Basket.Items)
            {
                var result =await product.GetByIdAsync(item.Id)
                    ?? throw new NotImplementedException();
                var productOrder = new ProductItemOrdered()
                {
                 ProductId=result.Id,
                 ProductName=result.Name,
                 PictureUrl=result.PictureUrl,
                };
                var orderItem = new OrderItem()
                {
                   Product=productOrder,
                   Price=result.Price,
                   Quantity=item.Quantity
                };
                Items.Add(orderItem);
            }

            var deliveryMethod=await _unitOfWork.Repository<DeliveryMethod, int>().GetByIdAsync(order.DeliveryMethodId);
            var delivery = new DeliveryMethod()
            {
                ShortName = deliveryMethod.ShortName,
                DeliveryTime = deliveryMethod.DeliveryTime,
                Description = deliveryMethod.Description,
                Price = deliveryMethod.Price
            };
            var subtotal = Items.Sum(I => I.Quantity * I.Price);
            var orderResult = new Order()
            {
                UserEmail=Email,
                DeliveryMethod=deliveryMethod,
                Items=Items,
                Address=address,
                SubTotal=subtotal,
            };
           await _unitOfWork.Repository<Order,Guid>().AddAsync(orderResult);
           await _unitOfWork.SaveChangesAsync();
           return _mapper.Map<Order, OrderToReturnDto>(orderResult);
        }

        public async Task<IEnumerable<DeliveryMethodDto>> GetDeliveryMethods()
        {
            var Delivary= await _unitOfWork.Repository<DeliveryMethod, int>().GetAllAsync();
            return _mapper.Map<IEnumerable<DeliveryMethod>, IEnumerable<DeliveryMethodDto>>(Delivary);
        }

        public async Task<IEnumerable<OrderToReturnDto>> GetOrders(string Email)
        {
            var OrderSpecification = new OrderSpecifications(Email);
            var order=await _unitOfWork.Repository<Order,Guid>().GetAllAsyncWithSpecification(OrderSpecification);
            return _mapper.Map<IEnumerable<Order>, IEnumerable<OrderToReturnDto>>(order);

        }
        public async Task<OrderToReturnDto> GetOrderById(Guid Id)
        {
            var OrderSpecification = new OrderSpecifications(Id);
            var order = await _unitOfWork.Repository<Order, Guid>().GetByIdAsyncWithSpecification(OrderSpecification);
            return _mapper.Map<Order,OrderToReturnDto>(order);
        }

    }
}
