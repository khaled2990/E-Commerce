using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesAbstraction
{
    public interface IServiceManager
    {
        IProductService productService();
        IBasketService basketService();
        IAuthenticationService AuthenticationService();
        IOrderService orderService();
    }
}
