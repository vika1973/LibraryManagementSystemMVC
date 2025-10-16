using LibraryManagementSystemMVC.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LibraryManagementSystemMVC
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            string connsctionString = Configuration.GetConnectionString("DefaultConnection");
            services.AddDbContext<LibraryDbContext>(options => options.UseSqlServer(connsctionString));
           
            services.AddControllersWithViews()
                .AddViewOptions(options =>
                {
                    options.HtmlHelperOptions.ClientValidationEnabled = true;
                });

            services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/account/signin"; // куди перенаправляти, якщо неавторизований
                    options.AccessDeniedPath = "/account/denied"; // якщо немає прав доступу
                    options.ExpireTimeSpan = TimeSpan.FromDays(7); // термін дії куки
                });

            services.AddHttpContextAccessor();
            services.AddSession();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseRouting();

            app.UseStaticFiles();

            app.UseSession();

            // Додавання у пайплайн обробки запиту middleware автентифікації та авторизації
            // На цьому етапі буде виконана авторизація за вказанними схемами (в нашому випадку - Cookies)

            // При аутентифікації, додаток перевірить наявність Cookie автентифікації, 
            // спробує видобути з нього дані про користувача та розмістити їх у спеціальний об'єкт 
            // у контексті обробки запиту. (HttpContext.User)
            app.UseAuthentication();

            // На етапі авторизації додаток перевірить, чи є у користувача доступ до ресурсу, який запитується
            // Наприклад, якщо неавтентифікований користувач звернеться до методу дії, декорованному 
            // атрибутом Authorize, запит не пройде авторизацію та додаток переспрямує кристувача на сторінку для логіну
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapDefaultControllerRoute();
            });

        }
    }
}
