using DomainLayer.Contracts;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistance.GenericRepositories
{
    public class CacheRepository(IConnectionMultiplexer _connection) : ICacheRepository
    {

        private readonly IDatabase _database= _connection.GetDatabase();
        public async Task<string?> GetAsync(string key)
        {
            var cachevalue=await _database.StringGetAsync(key);
            return cachevalue.IsNullOrEmpty?null:cachevalue.ToString();
        }

        public async Task SetAsync(string key, object value, TimeSpan time)
        {
            await _database.StringSetAsync(key, value.ToString(), time);
        }
    }
}
