using DomainLayer.Contracts;
using DomainLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistance.GenericRepositories
{
    public class GenericRepository<Entity, Key> : IGenericRepository<Entity, Key> where Entity : BaseEntity<Key>
    {
        private readonly StoreDbContext _dbContext;

        public GenericRepository(StoreDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task AddAsync(Entity entity)
        {
            await _dbContext.Set<Entity>().AddAsync(entity);
        } 

        public async Task<IEnumerable<Entity>> GetAllAsync()
        {
          return  await _dbContext.Set<Entity>().ToListAsync();
        }
        public async Task<Entity> GetByIdAsync(Key id)
        {
            return await _dbContext.Set<Entity>().FindAsync(id);
        }


        public void Remove(Entity entity)
        {
             _dbContext.Set<Entity>().Remove(entity);
        }

        public void Update(Entity entity)
        {
            _dbContext.Set<Entity>().Update(entity);
        }


        public async Task<IEnumerable<Entity>> GetAllAsyncWithSpecification(ISpecifications<Entity, Key> specifications)
        {
            return await SpecificationEvaluator.CreateQuery(_dbContext.Set<Entity>(),specifications).ToListAsync();
        }


        public async Task<Entity> GetByIdAsyncWithSpecification(ISpecifications<Entity, Key> specifications)
        {
            return await SpecificationEvaluator.CreateQuery(_dbContext.Set<Entity>(), specifications).FirstOrDefaultAsync();
        }

        public async Task<int> GetTotalCount(ISpecifications<Entity, Key> specifications)
        {
            return await SpecificationEvaluator.CreateQuery(_dbContext.Set<Entity>(),specifications).CountAsync();
        }
    }
}
