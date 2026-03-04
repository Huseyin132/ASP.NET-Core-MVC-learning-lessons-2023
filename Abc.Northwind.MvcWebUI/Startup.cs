using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Abc.Northwind.Business.Abstract;
using Abc.Northwind.Business.Concrete;
using Abc.Northwind.DataAccess.Concrete.EntityFramework;
using Abc.Northwind.DataAccess.Abstract;
using Abc.Northwind.MvcWebUI.Middlewares;
using Abc.Northwind.MvcWebUI.Services;
using Microsoft.EntityFrameworkCore;
using Abc.Northwind.MvcWebUI.Entities;
using Microsoft.AspNetCore.Identity;

namespace Abc.Northwind.MvcWebUI
{
    public class Startup
    {
        // This method gets called by the runtime. Use this method to add services to the container.
        // For more information on how to configure your application, visit https://go.microsoft.com/fwlink/?LinkID=398940
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddScoped<IProductService, ProductManager>();
            services.AddScoped<IProductDal, EfProductDal>();
            services.AddScoped<ICategoryService, CategoryManager>();
            services.AddScoped<ICategoryDal, EfCategoryDal>();
            services.AddSingleton<ICartSessionService, CartSessionService>();
            services.AddScoped<ICartService, CartService>();
           // services.AddScoped<UserManager<CustomIdentityUser>>();
            services.AddDbContext<CustomIdentityDbContext>
                (options => options.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=Northwind;Trusted_Connection=true"));
            //services.AddIdentity<CustomIdentityUser, CustomIdentityRole>()
            //    .AddEntityFrameworkStores<CustomIdentityDbContext>()
            //    .AddDefaultTokenProviders();
            services.AddIdentityCore<CustomIdentityUser>()
                .AddRoles<CustomIdentityRole>()
                .AddEntityFrameworkStores<CustomIdentityDbContext>();



            services.AddMvc();
            services.AddSession();
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddDistributedMemoryCache();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            app.UseFileServer();
            
            app.UseSession();
        
            app.UseHttpsRedirection();
             app.UseStaticFiles();
           
            app.UseRouting();
            app.UseAuthorization();
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(name:"default",pattern:"{controller=Product}/{action=Index}/{id?}" );
                endpoints.MapRazorPages();
            });

           
            app.UseNodeModules(env.ContentRootPath);


        }
    }
}
