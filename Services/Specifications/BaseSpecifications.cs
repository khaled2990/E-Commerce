using DomainLayer.Contracts;
using DomainLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Services.Specifications
{
  public  abstract class BaseSpecifications<Entity, key> : ISpecifications<Entity, key> where Entity : BaseEntity<key>
    { 
        
        public Expression<Func<Entity, bool>>? Criteria { get; set; } = null;
        public List<Expression<Func<Entity, object>>> IncludeExpression { get; set; } = [];
        public Expression<Func<Entity, object>> OrderAsc { get; set; }
        public Expression<Func<Entity, object>> OrderDesc { get; set; }
        public int skip { get ; set ; }
        public int take { get ; set; }
        public bool IsPagination { get; set; }=false;

        public  void AddCriteria(Expression<Func<Entity, bool>> expression)
        {
            Criteria=expression;
        }
        public void OrderByAsc(Expression<Func<Entity, object>> expression)=> OrderAsc=expression;
        public void OrderByDesc(Expression<Func<Entity, object>> expression)=> OrderDesc=expression;
        public  void AddInclude(Expression<Func<Entity, object>> expression)
        {
            IncludeExpression.Add(expression);
        }

        public void TakeAndSkip(int x,int y)
        {
            IsPagination=true;
            skip = x;
            take = y;
        }
    }
}
