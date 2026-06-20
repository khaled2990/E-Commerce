using AutoMapper;
using DomainLayer.Contracts;
using DomainLayer.Models.IdentityModule;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using ServicesAbstraction;
using System; 
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class ServiceManager(IUnitOfWork unitOfWork, IMapper mapper, IBasketRepository basketRepository , UserManager<ApplicationUser> userManager,IConfiguration configuration) : IServiceManager
    {

        private readonly Lazy<IProductService> product = new Lazy<IProductService>(() => new ProductService(unitOfWork,mapper));

        private readonly Lazy<IBasketService> basket = new Lazy<IBasketService>(() => new BasketService(basketRepository, mapper));
        private readonly Lazy<IAuthenticationService> Auth = new Lazy<IAuthenticationService>(() => new AuthenticationService(userManager, configuration,mapper));
        private readonly Lazy<IOrderService> order = new Lazy<IOrderService>(() => new OrderService(mapper, basketRepository,unitOfWork));

        public   IProductService productService()
        {
            return product.Value;
        }

        public IBasketService basketService()
        {
            return basket.Value;
        }

        public IAuthenticationService AuthenticationService()
        {
            return Auth.Value;
        }

        public IOrderService orderService()
        {
            return order.Value;
        }
    }
}
