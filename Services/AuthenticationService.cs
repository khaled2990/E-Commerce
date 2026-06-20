using AutoMapper;
using DomainLayer.Models.IdentityModule;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using ServicesAbstraction;
using Shared.DataTransferObject.IdentityDtos;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;

        public AuthenticationService(UserManager<ApplicationUser> userManager , IConfiguration configuration, IMapper mapper)
        {
            _userManager = userManager;
            _configuration = configuration;
            _mapper = mapper;
        }
        public async Task<UserDto?> Login(LoginDto loginDto)
        {
            var user= await _userManager.FindByEmailAsync(loginDto.Email);
            if (user is null)
            {
                return null;
            }
            var ispassvalid=await _userManager.CheckPasswordAsync(user, loginDto.Password);

            if (ispassvalid)
            {
                return new UserDto()
                {
                    Email=loginDto.Email,
                    DisplayName=user.DisplayName,
                    Token= await CreateToken(user)
                };
            }
            return null;
        }

        public async Task<UserDto?> Register(RegiterDto regiterDto)
        {
            var user = new ApplicationUser()
            {
                DisplayName=regiterDto.DisplayName,
                Email=regiterDto.Email,
                PhoneNumber=regiterDto.PhoneNumber,
                UserName=regiterDto.UserName,
            };
            var IsValid= await _userManager.CreateAsync(user,regiterDto.Password);
            if (IsValid.Succeeded)
            {
                return new UserDto()
                {
                    Email = regiterDto.Email,
                    DisplayName = regiterDto.DisplayName,
                    Token = await CreateToken(user)
                };
            }
            return null;
        }

        public async Task<bool> CheckEmail(string email)
        {
            var user =await _userManager.FindByEmailAsync(email);
            return user is not null;
        }

        public  async Task<UserDto?> GetCurrentUser(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user is null) return null;
            return new UserDto
            {
                Email = user.Email!,
                DisplayName = user.DisplayName,
                Token = await CreateToken(user)


            };
        }

        public  async Task<AddressDto?> GetCurrentUserAdderss(string email)
        {
            var user= await  _userManager.Users.Include(u=>u.address).FirstOrDefaultAsync(u=>u.Email==email);
            if (user is null) return null;
            if(user.address is not null)
            {
               return _mapper.Map<Address, AddressDto>(user.address); 
            }
            return null;
        }
        public async Task<AddressDto?> UpdateCurrentUserAddress(string email, AddressDto addressDto)
        {
            var user = await _userManager.Users.Include(u => u.address).FirstOrDefaultAsync(u => u.Email == email);
            if (user is null) return null;
            if(user.address is not null)
            {
                user.address.City = addressDto.City;
                user.address.Country = addressDto.Country;
                user.address.FirstName = addressDto.FirstName;
                user.address.LastName = addressDto.LastName;
                user.address.Street = addressDto.Street;
            }
            else
            {
                user.address = _mapper.Map<AddressDto, Address>(addressDto);
               
            }
           await  _userManager.UpdateAsync(user);


            return _mapper.Map<Address, AddressDto>(user.address);

        }


        public async Task<string> CreateToken(ApplicationUser user)
        {
            var Claims = new List<Claim>()
            {
                new Claim(ClaimTypes.Email, user.Email!),
                new Claim(ClaimTypes.Name, user.UserName!),
                new Claim(ClaimTypes.NameIdentifier, user.Id)
            };
            var Role=await _userManager.GetRolesAsync(user);
            foreach (var role in Role)
            {
                Claims.Add(new Claim( ClaimTypes.Role,role));
            }
            var SecurityKey = _configuration["TokenOptions:SecurityKey"];
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecurityKey!));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken( 
                issuer: _configuration["TokenOptions:Issuer"],
                audience: _configuration["TokenOptions:Audience"] ,
                claims: Claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials:creds

                );

            return new JwtSecurityTokenHandler().WriteToken(token);

        }

    }
}
