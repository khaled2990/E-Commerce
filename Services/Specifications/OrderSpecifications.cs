using DomainLayer.Models.OrderModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Specifications
{
    public class OrderSpecifications: BaseSpecifications<Order,Guid>
    {
        public OrderSpecifications(string Email)
        {
            AddCriteria(e => e.UserEmail == Email);
            AddInclude(e => e.DeliveryMethod);
            AddInclude(e => e.Items);
        }
        public OrderSpecifications(Guid id)
        {
            AddCriteria(e => e.Id==id);
            AddInclude(e => e.DeliveryMethod);
            AddInclude(e => e.Items);
        }
    }
}
