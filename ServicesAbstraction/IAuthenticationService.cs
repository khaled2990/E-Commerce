using Shared.DataTransferObject.IdentityDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesAbstraction
{
    public interface IAuthenticationService
    {
        // login 
      public Task<UserDto?> Login(LoginDto loginDto);


        // register

        public Task<UserDto?> Register(RegiterDto regiterDto);
        public  Task<bool> CheckEmail(string email);
        public  Task<UserDto?> GetCurrentUser(string email);

        public Task<AddressDto?> GetCurrentUserAdderss(string email);

        public Task<AddressDto?> UpdateCurrentUserAddress(string email,AddressDto address);



    }
}
