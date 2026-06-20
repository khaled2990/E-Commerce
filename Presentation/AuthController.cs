using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using ServicesAbstraction;
using Shared.DataTransferObject.IdentityDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController:ControllerBase
    {
        private readonly IServiceManager _serviceManager;

        public AuthController(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }

        [HttpPost("Login")]
        public async Task<ActionResult<UserDto>> Login(LoginDto loginDto)
        {
            var user = await _serviceManager.AuthenticationService().Login(loginDto);
            if(user is not  null)
            {
                return  Ok(user);
            }
            return NotFound();
        }
        [HttpPost("Register")]
        public async Task<ActionResult<UserDto>> Register(RegiterDto regiterDto)
        {
            var user = await _serviceManager.AuthenticationService().Register(regiterDto);
            if(user is not null)
            {
                return Ok(user);
            }
            return BadRequest();
            
        }


        [HttpGet("CheckEmail")]
        public async Task<ActionResult<bool>> CheckEmail(string email)
        {
            var user= await _serviceManager.AuthenticationService().CheckEmail(email);
            return Ok(user);
        }

        [HttpGet("GetCurrentUser")]

        public async Task<ActionResult<UserDto>> GetCurrentUser(string email)
        {
            var user = await _serviceManager.AuthenticationService().GetCurrentUser(email);
            if (user is not null)
            {
                return Ok(user);
            }
            return NotFound();
        }

        [HttpGet("GetCurrentUserAdderss")]
        public async Task<ActionResult<AddressDto>> GetCurrentUserAdderss(string email)
        {
            var user = await _serviceManager.AuthenticationService().GetCurrentUserAdderss(email);
            if (user is null) return NotFound();
            return Ok(user);    
        }

        [HttpPut("UpdateCurrentUserAddress")]
        public async Task<ActionResult<AddressDto>> UpdateCurrentUserAddress(string email, AddressDto address)
        {
            var user = await _serviceManager.AuthenticationService().UpdateCurrentUserAddress(email, address);
            if( user is null) return NotFound();
            return Ok(user);
        }
    }
}
