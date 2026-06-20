using DomainLayer.Contracts;
using DomainLayer.Models;
using DomainLayer.Models.IdentityModule;
using DomainLayer.Models.OrderModule;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Persistance.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Persistance.Data
{
    public class DataSeeding:IDataSeeding
    {
        private readonly StoreDbContext _dbContext;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly StoreIdentityDbContext _identityDbContext;

        public DataSeeding(StoreDbContext dbContext, UserManager<ApplicationUser> userManager,RoleManager<IdentityRole> roleManager, StoreIdentityDbContext identityDbContext)
        {
            _dbContext = dbContext;
            _userManager = userManager;
            _roleManager = roleManager;
            _identityDbContext = identityDbContext;
        }
        public void AddData()
        {
            try
            {
                if (_dbContext.Database.GetPendingMigrations().Any())
                {
                    _dbContext.Database.Migrate();
                }
                if (!_dbContext.Brands.Any())
                {
                    var result = File.ReadAllText(@"..\Persistance\Data\DataSeed\brands.json");
                    var brands = JsonSerializer.Deserialize <List< ProductBrand>>(result);
                    if(brands is not null && brands.Any())
                        _dbContext.Set<ProductBrand>().AddRange(brands);
                }
                if (!_dbContext.Types.Any())
                {
                    var result = File.ReadAllText(@"..\Persistance\Data\DataSeed\types.json");
                    var types = JsonSerializer.Deserialize<List<ProductType>>(result);
                    if (types is not null && types.Any())
                        _dbContext.Set<ProductType>().AddRange(types);
                }
                if (!_dbContext.Products.Any())
                {
                    var result = File.ReadAllText(@"..\Persistance\Data\DataSeed\products.json");
                    var products = JsonSerializer.Deserialize<List<Product>>(result);
                    if (products is not null&&products.Any())
                        _dbContext.Set<Product>().AddRange(products);
                }
                if (!_dbContext.Set<DeliveryMethod>().Any())
                {
                    var result = File.ReadAllText(@"..\Persistance\Data\DataSeed\delivery.json");
                    var Delivery = JsonSerializer.Deserialize<List<DeliveryMethod>>(result);
                    if (Delivery is not null&& Delivery.Any())
                        _dbContext.Set<DeliveryMethod>().AddRange(Delivery);
                }
                _dbContext.SaveChanges();
            }
            catch
            {

            }
        }

        public async void AddIdentity()
        {
            try 
            {

                //    var user03 = new ApplicationUser()
                //    {
                //        DisplayName = "Khaled Mohalmed",
                //        Email = "KhaledMohamed@gmail.com",
                //        PhoneNumber = "01152916595",
                //        UserName = "KhaledMohamed"
                //    };
                //await _userManager.CreateAsync(user03, "P@ssw0rd");
                //await _userManager.AddToRoleAsync(user03, "Admin");
                //await _identityDbContext.SaveChangesAsync();

                if (!_roleManager.Roles.Any())
                {
                    await _roleManager.CreateAsync(new IdentityRole("Admin"));
                    await _roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                }
                if (!_userManager.Users.Any())
                {
                    var user01 = new ApplicationUser()
                    {
                        DisplayName = "Khaled Hadad",
                        Email = "Khaled@gmail.com",
                        PhoneNumber = "01152916595",
                        UserName = "KhaledHadad"
                    };
                    var user02 = new ApplicationUser()
                    {
                        DisplayName = "Mohamed Hadad",
                        Email = "Mohamed@gmail.com",
                        PhoneNumber = "01152916595",
                        UserName = "MohamedHadad"
                    };
                    await _userManager.CreateAsync(user01, "P@ssw0rd");
                    await _userManager.CreateAsync(user02, "P@ssw0rd");
                }
               //await _identityDbContext.SaveChangesAsync();
            }
            catch
            {

            }
        }
    }
}
