using AutoMapper;
using DomainLayer.Contracts;
using DomainLayer.Exceptions;
using DomainLayer.Models.BasketModule;
using ServicesAbstraction;
using Shared.DataTransferObject.BasketDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class BasketService: IBasketService
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IMapper _mapper;

        public BasketService(IBasketRepository basketRepository, IMapper mapper)
        {
            _basketRepository = basketRepository;
            _mapper = mapper;
        }

        public async Task<bool> DeleteBasketAsync(string id)
        {
            return await _basketRepository.DeleteBasketAsync(id);
        }

        public async Task<BasketDto?> GetBasketAsync(string id)
        {
            var result=await _basketRepository.GetBasketAsync(id);

            if (result is  null) return null;
            var basket= _mapper.Map<CustomerBasket, BasketDto>(result); 
            return basket;
        }
        public async Task<BasketDto?> CreateOrDeleteAsync(BasketDto basketDto)
        {
            var basket = _mapper.Map<BasketDto, CustomerBasket>(basketDto);

            var result = await _basketRepository.CreateOrUpdateBasketAsync(basket, TimeSpan.FromDays(30));
            if (result is null) return null;
            return await GetBasketAsync(basket.Id);
        }

    }
}
