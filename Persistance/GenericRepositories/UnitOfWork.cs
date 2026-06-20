using DomainLayer.Contracts;
using DomainLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistance.GenericRepositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly Dictionary<string, object> _repository=[];
        private readonly StoreDbContext _storeDbContext;
        public UnitOfWork(StoreDbContext storeDbContext)
        {
            _storeDbContext = storeDbContext;
        }
         
        public IGenericRepository<Entity, Key> Repository<Entity, Key>() where Entity : BaseEntity<Key>
        {
            var name=typeof(Entity).Name;
            if (_repository.TryGetValue(name, out object? repository))
            {
                return (IGenericRepository<Entity, Key>) repository;
            }
            else
            {
                var Repo=new GenericRepository<Entity, Key>(_storeDbContext);
                _repository.Add(name, Repo);
                return Repo;
            }
        }

        public async Task<int> SaveChangesAsync()
        {
           return  await _storeDbContext.SaveChangesAsync();
        }
    }
}
