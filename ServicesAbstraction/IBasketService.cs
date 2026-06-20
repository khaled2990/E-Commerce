using Shared.DataTransferObject.BasketDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesAbstraction
{
    public interface IBasketService
    {
        public Task<BasketDto?> GetBasketAsync(string id);
        public Task<BasketDto?> CreateOrDeleteAsync(BasketDto basket);
        public Task<bool> DeleteBasketAsync (string id);

    }
}
