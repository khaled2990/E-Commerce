using DomainLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Contracts
{
    public interface IGenericRepository<Entity,Key> where Entity : BaseEntity<Key>
    {
        Task<IEnumerable<Entity>> GetAllAsync();
        Task<Entity> GetByIdAsync(Key id);
        Task AddAsync(Entity entity);
        void Remove(Entity entity);
        void Update(Entity entity);
        Task<IEnumerable<Entity>> GetAllAsyncWithSpecification(ISpecifications<Entity, Key> specifications);
        Task<Entity> GetByIdAsyncWithSpecification(ISpecifications<Entity,Key> specifications);
        Task<int> GetTotalCount(ISpecifications<Entity,Key> specifications);
    }
}
