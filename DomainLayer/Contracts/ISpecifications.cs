using DomainLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Contracts
{
    public interface ISpecifications<Entity, Key> where Entity : BaseEntity<Key>
    {
        public Expression<Func<Entity,bool>> Criteria { get; set; }
        public int skip { get; set; }
        public int take { get; set; }
        public bool IsPagination { get; set; }
        public Expression<Func<Entity,object>> OrderAsc { get; set; }
        public Expression<Func<Entity,object>> OrderDesc { get; set; }

        public List<Expression<Func<Entity, object>>> IncludeExpression { get; set; }

    }
}
