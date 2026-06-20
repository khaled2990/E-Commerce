using Shared;
using Shared.DataTransferObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesAbstraction
{
    public interface IProductService
    {
        // get products
        Task<ProductPagination> GetProductsAsync(ProductQueryParams queryParams);

        // get product by id
        Task<ProductDto> GetProductByIdAsync(int id);

        // get brand
        Task<IEnumerable<BrandDto>> GetBrandsAsync();


        // get type

        Task<IEnumerable<TypeDto>> GetTypesAsync();

    }
}
