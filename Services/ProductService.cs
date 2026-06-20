using AutoMapper;
using DomainLayer.Contracts;
using DomainLayer.Exceptions;
using DomainLayer.Models;
using Services.Specifications;
using ServicesAbstraction;
using Shared;
using Shared.DataTransferObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductService(IUnitOfWork unitOfWork ,IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<IEnumerable<BrandDto>> GetBrandsAsync()
        {
            var brand= await _unitOfWork.Repository<ProductBrand,int>().GetAllAsync();

            return _mapper.Map<IEnumerable<ProductBrand>,IEnumerable<BrandDto>>(brand);
        }
        public async Task<ProductPagination> GetProductsAsync(ProductQueryParams queryParams)
        {
            var productsBaseSpecification = new ProductsWithBrandAndTypeSpecifications(queryParams);
            var count = new ProductsTotalCount(queryParams);
            var product = await _unitOfWork.Repository<Product, int>().GetAllAsyncWithSpecification(productsBaseSpecification);
            var productcount = await _unitOfWork.Repository<Product, int>().GetTotalCount(count);
            var data = _mapper.Map<IEnumerable<Product>, IEnumerable<ProductDto>>(product);

            var Pagination = new ProductPagination
            {
                PageSize = queryParams.PageSize, 
                PageIndex = queryParams.PageIndex,
                TotalCount = productcount,
                Data = data
            };
            return Pagination;
            //var product = await _unitOfWork.Repository<Product, int>().GetAllAsync();

            //return _mapper.Map<IEnumerable<Product>, IEnumerable<ProductDto>>(product);
        }

        public async Task<IEnumerable<TypeDto>> GetTypesAsync()
        {
            var type = await _unitOfWork.Repository<ProductType, int>().GetAllAsync();

            return _mapper.Map<IEnumerable<ProductType>, IEnumerable<TypeDto>>(type);
        }
        public async Task<ProductDto> GetProductByIdAsync(int id)
        {
            var productsBaseSpecification = new ProductsWithBrandAndTypeSpecifications(id);

            var product = await _unitOfWork.Repository<Product, int>().GetByIdAsyncWithSpecification(productsBaseSpecification);
            if(product is null)
            {
                throw new ProductNotFoundException(id);
            }
            return _mapper.Map<Product,ProductDto>(product);
            //var product = await _unitOfWork.Repository<Product, int>().GetByIdAsync(id);
            //return _mapper.Map<Product,ProductDto>(product);
        }

    }
}
