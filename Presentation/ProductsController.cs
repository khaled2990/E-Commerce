using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Presentation.Attribute;
using ServicesAbstraction;
using Shared;
using Shared.DataTransferObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation
{
    [ApiController]
    [Route("Api/[Controller]")]
    public class ProductsController:ControllerBase
    {

        private readonly IServiceManager _serviceManager;
        public ProductsController(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }
        //[Authorize(Roles = "Admin")]
        [HttpGet]
        [Cache]
        public async Task<ActionResult<IEnumerable<ProductPagination>>> GetProducts([FromQuery]ProductQueryParams queryParams)
        {
            var res = await _serviceManager.productService().GetProductsAsync(queryParams);
           
            return Ok(res);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetProductById(int id)
        {
            var res = await _serviceManager.productService().GetProductByIdAsync(id);

            return Ok(res);

        }
        [HttpGet("Brand")]
        public async Task<ActionResult<IEnumerable<BrandDto>>> GetBrands()
        {
            var res = await _serviceManager.productService().GetBrandsAsync();
            return Ok(res);
        }
        [HttpGet("Type")]
        public async Task<ActionResult<IEnumerable<BrandDto>>> GetTypes()
        {
            var res = await _serviceManager.productService().GetTypesAsync();
            return Ok(res);
        }

    }
}
