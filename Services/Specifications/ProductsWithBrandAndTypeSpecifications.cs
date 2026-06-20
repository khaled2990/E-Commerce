using DomainLayer.Models;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Specifications
{
    public class ProductsWithBrandAndTypeSpecifications : BaseSpecifications<Product, int> 
    {

        public ProductsWithBrandAndTypeSpecifications(ProductQueryParams queryParams)
        {
            AddInclude(p => p.Brand);
            AddInclude(p => p.Type);

            AddCriteria(p =>  (!queryParams.BrandId.HasValue || p.BrandId == queryParams.BrandId)
                              &&  (!queryParams.TypeId.HasValue || p.TypeId == queryParams.TypeId)
                              && (string.IsNullOrWhiteSpace(queryParams.SearchValue) || p.Name.ToLower().Contains(queryParams.SearchValue.ToLower())));
            switch (queryParams.sortingOption)
            {
                case ProductSortingOption.OrderNameAsc:
                    OrderByAsc(p => p.Name);
                    break;
                case ProductSortingOption.OrderNameDesc:
                    OrderByDesc(p => p.Name);
                    break;
                case ProductSortingOption.OrderPriceAsc:
                    OrderByAsc(p => p.Price);
                    break;
                case ProductSortingOption.OrderPriceDesc:
                    OrderByDesc(p => p.Price);
                    break;
                default:
                    OrderByAsc(p => p.Id);
                    break;
            }
            TakeAndSkip((queryParams.PageIndex - 1) * queryParams.PageSize, queryParams.PageSize);
        }
        public ProductsWithBrandAndTypeSpecifications(int id)
        {
            AddInclude(p => p.Brand);
            AddInclude(p => p.Type);
            AddCriteria(p => p.Id == id);
        }
    }
}
