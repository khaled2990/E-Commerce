using DomainLayer.Contracts;
using DomainLayer.Models.BasketModule;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Persistance.GenericRepositories
{
    public class BasketRepository(IConnectionMultiplexer _connection) : IBasketRepository
    { 
        private readonly IDatabase database = _connection.GetDatabase();
        public async Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket basket, TimeSpan? TimeToLive)
        {
            var res = JsonSerializer.Serialize(basket);
            var flag= await database.StringSetAsync(basket.Id,res, TimeToLive?? TimeSpan.FromDays(30));
            if (flag)
            {
                return await GetBasketAsync(basket.Id);
            }
            else
            {
                return null;
            }
        }

        public async Task<bool> DeleteBasketAsync(string id)
        {
            return await database.KeyDeleteAsync(id);
        }

        public async Task<CustomerBasket?> GetBasketAsync(string id)
        {
            var basket= await database.StringGetAsync(id);
            if(basket.IsNullOrEmpty)return null;
            return  JsonSerializer.Deserialize<CustomerBasket>(basket!);
        }
    }
}
