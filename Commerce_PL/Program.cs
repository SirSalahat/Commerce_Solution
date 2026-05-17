
using Azure;
using Commerce_BLL.Services.Classes;
using Commerce_BLL.Services.Interfaces;
using Commerce_DAL;
using Commerce_DAL.ApplicationDbContextFolder;
using Commerce_DAL.Models;
using Commerce_DAL.Repositories.Classes;
using Commerce_DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using Stripe;
using System.Text;

namespace Commerce_PL
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddDbContext<ApplicationDbContext>(x => x.UseSqlServer(builder.Configuration.GetConnectionString("MyConnection")));
          
            builder.Services.AddScoped<IProductRepository, ProductRepository>(); 
            builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
            builder.Services.AddScoped<ICartRepository, CartRepository>();
            builder.Services.AddScoped<IOrderRepository, OrderRepository>();
            builder.Services.AddScoped<IOrderItemRepository, OrderItemRepository>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<ICheckoutRepository, CheckoutRepository>();
            builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
            builder.Services.AddScoped<ICategoryService, CategoryService>();
            builder.Services.AddScoped<ICartService, CartService>();
            builder.Services.AddScoped<ICheckoutService,  Commerce_BLL.Services.Classes.CheckoutService>();
            builder.Services.AddScoped<IProductService, Commerce_BLL.Services.Classes.ProductService>();
            builder.Services.AddScoped<SeedData>();
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(
                options => 
                {
                    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(1);
                    options.Lockout.MaxFailedAccessAttempts = 3;
                }

            ).AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders();



            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            var userPolicy = "";
            builder.Services.AddCors(options=>options.AddPolicy(name:userPolicy, policy =>
            {
                policy.AllowAnyOrigin();
            }));
            builder.Services.Configure<StripeSettings>(builder.Configuration.GetSection("Stripe"));
            StripeConfiguration.ApiKey = builder.Configuration["Stripe:SecretKey"];
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>{
                options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false ,
        ValidateAudience = false,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("0c414eab58208759f966b72b8f197d82f6acd22bfd7db906463ced598b7757cb"))
    };
});
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();

            }

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseCors(userPolicy);
            app.UseAuthorization();
            app.MapGet("/", () => Results.Redirect("/scalar"));
            
            app.MapControllers();
            var scope = app.Services.CreateScope();
            var objectOfSeedData = scope.ServiceProvider.GetRequiredService<SeedData>();
            objectOfSeedData.Migration();
            app.Run();
        }
    }
}
