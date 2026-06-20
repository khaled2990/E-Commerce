using DomainLayer.Models;
using ServicesAbstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class ServiceManagerWithFactoryDelegate : IServiceManager
    {
        private readonly Func<IProductService> _product;
        private readonly Func<IAuthenticationService> _auth;
        private readonly Func<IBasketService> _basket;
        private readonly Func<IOrderService> _order;

        public ServiceManagerWithFactoryDelegate(Func<IProductService> Product,Func<IAuthenticationService> Auth
            
            , Func<IBasketService> Basket, Func<IOrderService> order
            )
        {
            _product = Product;
            _auth = Auth;
            _basket = Basket;
            _order = order;
        }
        public IAuthenticationService AuthenticationService()
        {
            return _auth.Invoke();
        }

        public IBasketService basketService()
        {
            return _basket.Invoke();
        }

        public IOrderService orderService()
        {
            return _order.Invoke();
        }

        public IProductService productService()
        {
            return _product.Invoke();
        }
    }
}
