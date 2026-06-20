using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using ServicesAbstraction;
using Shared.DataTransferObject.BasketDtos;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation
{
    [ApiController]
    [Route("api/[Controller]")]
    public class BasketController:ControllerBase
    {
        private readonly IServiceManager _serviceManager;

      public  BasketController(IServiceManager serviceManager)
        {
           _serviceManager = serviceManager;
        }

        [HttpGet]
        public async Task<ActionResult<BasketDto>> GetBasket(string id)
        {
            var result = await _serviceManager.basketService().GetBasketAsync(id);
            if (result is not null)
            {
                return Ok(result);
            }
            return NotFound();
        }

        [HttpPost]

        public async Task<ActionResult<BasketDto>> CreateOrUpdate(BasketDto basketDto)
        {

            var result =await _serviceManager.basketService().CreateOrDeleteAsync(basketDto);
            if (result is not null)
            {
                return Ok(result);
            }
            return BadRequest();
        }
        [HttpDelete]
        public async Task<ActionResult<bool>> DeleteBasket(string id)
        {
            return Ok( await _serviceManager.basketService().DeleteBasketAsync(id));
        }

    }
}
