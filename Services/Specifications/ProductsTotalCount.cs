using DomainLayer.Models;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Specifications
{
    public class ProductsTotalCount:BaseSpecifications<Product, int>
    {
        public ProductsTotalCount(ProductQueryParams queryParams)
        {
            AddCriteria(p => (!queryParams.BrandId.HasValue || p.BrandId == queryParams.BrandId)
                              && (!queryParams.TypeId.HasValue || p.TypeId == queryParams.TypeId)
                              && (string.IsNullOrWhiteSpace(queryParams.SearchValue) || p.Name.ToLower().Contains(queryParams.SearchValue.ToLower())));
        }
    }
}
