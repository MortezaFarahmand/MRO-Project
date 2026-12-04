using _0_Framework.Application;
using _0_Framework.Domain;
using _0_Framework.Infrastructure;
using AccountManagement.Configuration;
using BasicDataManagement.Configuration;
using BasicDataManagement.Infrastructure.EFCore;
using BasicDataManagement.Infrastructure.EFCore.Seeders;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OrganizationManagement.Configuration;
using OrganizationManagement.Presentation.Api;
using PartManagement.Configuration;
using PersonManagement.Configuration;
using System.Collections.Generic;
using System.Text.Encodings.Web;
using System.Text.Unicode;

namespace ServiceHost
{
    public class Startup
    {
        public IConfiguration Configuration { get; }

        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddHttpContextAccessor();
            var connectionString = Configuration.GetConnectionString("MROdb");
            OrganizationManagementBootstrapper.Configure(services, connectionString);
            PersonnelManagementBootstrapper.Configure(services, connectionString);
            BasicDataManagementBootstrapper.Configure(services, connectionString);
            AccountManagementBootstrapper.Configure(services, connectionString);
            PartManagementBootstrapper.Configure(services, connectionString);
            FleetManagementBootstrapper.Configure(services, connectionString);



            services.AddSingleton(HtmlEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Arabic));
            services.AddSingleton<IPasswordHasher, PasswordHasher>();
            services.AddTransient<IFileUploader, FileUploader>();
            services.AddTransient<IAuthHelper, AuthHelper>();
            services.AddTransient<IDomainEventDispatcher, NullDomainEventDispatcher>();
            //services.AddTransient<IZarinPalFactory, ZarinPalFactory>();
            //services.AddTransient<ISmsService, SmsService>();
            //services.AddTransient<IEmailService, EmailService>();

            services.Configure<CookiePolicyOptions>(options =>
            {
                options.CheckConsentNeeded = context => true;
                options.MinimumSameSitePolicy = SameSiteMode.Lax;
            });

            services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, o =>
                {
                    o.LoginPath = new PathString("/Account");
                    o.LogoutPath = new PathString("/Account");
                    o.AccessDeniedPath = new PathString("/AccessDenied");
                });

            services.AddAuthorization(options =>
                {
                    options.AddPolicy("AdminAera", builder =>
                    builder.RequireRole(new List<string> { Roles.Administrator, Roles.SystemUser }));

                    options.AddPolicy("organize", builder =>
                    builder.RequireRole(new List<string> { Roles.Administrator, Roles.SystemUser }));

                    options.AddPolicy("basicData", builder =>
                    builder.RequireRole(new List<string> { Roles.Administrator }));

                    options.AddPolicy("account", builder =>
                    builder.RequireRole(new List<string> { Roles.Administrator, Roles.SystemUser }));

                    options.AddPolicy("role", builder =>
                    builder.RequireRole(new List<string> { Roles.Administrator, Roles.SystemUser }));

                    options.AddPolicy("part", builder =>
                   builder.RequireRole(new List<string> { Roles.Administrator, Roles.SystemUser }));

                    options.AddPolicy("inventory", builder =>
                   builder.RequireRole(new List<string> { Roles.Administrator, Roles.SystemUser }));
                });

            services.AddRazorPages()
                .AddMvcOptions(options =>
                {
                    options.Filters.Add<SecurityPageFilter>();
                    options.Filters.Add<OrganizationCapabilityPageFilter>();
                })
                .AddRazorPagesOptions(options =>
                {
                    options.Conventions.AuthorizeAreaFolder("Administration", "/", "AdminAera");
                    options.Conventions.AuthorizeAreaFolder("Administration", "/Organization", "organize");
                    options.Conventions.AuthorizeAreaFolder("Administration", "/BasicData", "basicData");
                    options.Conventions.AuthorizeAreaFolder("Administration", "/Account", "account");
                    options.Conventions.AuthorizeAreaFolder("Administration", "/Part", "part");

                })
                .AddApplicationPart(typeof(OrganizationController).Assembly)
                ;

        }
        //services.AddWordPress(options => { });



        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseAuthentication();
            //app.UseWordPress();

            app.UseHttpsRedirection();

            app.UseStaticFiles();

            app.UseCookiePolicy();

            app.UseRouting();

            app.UseAuthorization();



            app.UseEndpoints(endpoints =>
            {
                endpoints.MapRazorPages();
                endpoints.MapControllers();
            });

            /////Seeders/////
            using (var scope = app.ApplicationServices.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<BasicDataContext>();
                AtaChapterDataSeeder.SeedAsync(dbContext).GetAwaiter().GetResult();
            }
            ////////////////
        }
    }
}
