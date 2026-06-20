
using DomainLayer.Contracts;
using DomainLayer.Models.IdentityModule;
using E_Commerce.CustomMiddelWares;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Persistance;
using Persistance.Data;
using Persistance.GenericRepositories;
using Persistance.Identity;
using Services;
using Services.ProductProfile;
using ServicesAbstraction;
using Shared.DataTransferObject;
using StackExchange.Redis;
using System.Text;

namespace E_Commerce
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);



            #region Add services to the container.
            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<StoreDbContext>(options =>
            { 
                options.UseSqlServer(builder.Configuration.GetConnectionString("defaultConnection"));
            });
            builder.Services.AddScoped<IDataSeeding, DataSeeding>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddAutoMapper(typeof(ServiceReferenceAssembly).Assembly);

            #region ServiceManagerWithFactoryDelegate
            builder.Services.AddScoped<IServiceManager, ServiceManagerWithFactoryDelegate>();

            builder.Services.AddScoped<IProductService, ProductService>();
            builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
            builder.Services.AddScoped<IBasketService, BasketService>();
            builder.Services.AddScoped<IOrderService, OrderService>();
            builder.Services.AddScoped<ICacheRepository, CacheRepository>();
            builder.Services.AddScoped<ICacheService, CacheService>();



            builder.Services.AddScoped<Func<IProductService>>(provider =>
                    () => provider.GetRequiredService<IProductService>());

            builder.Services.AddScoped<Func<IAuthenticationService>>(provider =>
                    () => provider.GetRequiredService<IAuthenticationService>());

            builder.Services.AddScoped<Func<IBasketService>>(provider =>
                    () => provider.GetRequiredService<IBasketService>());

            builder.Services.AddScoped<Func<IOrderService>>(provider =>
                    () => provider.GetRequiredService<IOrderService>());

            #endregion

            builder.Services.AddScoped<IBasketRepository, BasketRepository>();

            builder.Services.AddSingleton<IConnectionMultiplexer>((_) =>
            {
                return ConnectionMultiplexer.Connect(builder.Configuration.GetConnectionString("ConnectionRedis"));
            });

            builder.Services.AddDbContext<StoreIdentityDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("IdentityConnection"));
            });


            builder.Services.AddIdentityCore<ApplicationUser>(option =>
            {
                //option.Password.RequireLowercase = true;

            })
                            .AddRoles<IdentityRole>()
                            .AddEntityFrameworkStores<StoreIdentityDbContext>();


            builder.Services.AddAuthentication(config =>
            {
                config.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                config.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(option =>
            {
                option.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateIssuer = true,
                    ValidIssuer= builder.Configuration["TokenOptions:Issuer"],

                    ValidateAudience = true,
                    ValidAudience=builder.Configuration["TokenOptions:Audience"],

                    ValidateLifetime=true,

                    IssuerSigningKey= new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["TokenOptions:SecurityKey"]!))
                };
            });



            builder.Services.AddSwaggerGen(option =>
            {
                option.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
                {
                    In=ParameterLocation.Header,
                    Name="Authorization",
                    Type=SecuritySchemeType.ApiKey,
                    Scheme="Bearer"
                });
                option.AddSecurityRequirement(new OpenApiSecurityRequirement()
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Id = "Bearer",
                                Type = ReferenceType.SecurityScheme
                            }
                        },
                        new string[] {}
                    }
                });
                
            });

            #endregion



            var app = builder.Build();
             
          using  var scope=app.Services.CreateScope();
            var servere= scope.ServiceProvider.GetRequiredService<IDataSeeding>();
            servere.AddData();
            servere.AddIdentity();
            #region Configure the HTTP request pipeline.

            app.UseMiddleware<CostumExceptionHandlerMiddelWare>();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(Option=> {
                    Option.EnablePersistAuthorization();
                });
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseAuthorization();


            app.MapControllers(); 
            #endregion

            app.Run();
        }
    }
}
