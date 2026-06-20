using DomainLayer.Contracts;
using DomainLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistance
{
    public static class SpecificationEvaluator
    {
        public static IQueryable<Entity> CreateQuery<Entity,Key>(IQueryable<Entity> input , ISpecifications<Entity,Key> specifications) where Entity : BaseEntity<Key>
        {
            var Query = input;
            if(specifications.Criteria is not null)
                Query=Query.Where(specifications.Criteria);

            if(specifications.OrderAsc is not null)
            {
                Query=Query.OrderBy(specifications.OrderAsc);
            }
            if(specifications.OrderDesc is not null)
            {
                Query=Query.OrderByDescending(specifications.OrderDesc);
            }
            if (specifications.IsPagination)
            {
                Query=Query.Skip(specifications.skip).Take(specifications.take);    
            }
            if(specifications.IncludeExpression is not null)
            {
                //foreach (var item in specifications.IncludeExpression)
                //    Query = Query.Include(item);

                Query = specifications.IncludeExpression.Aggregate(Query, (current, Next) => current.Include(Next));
            }
            return Query;
        }
    }
}
