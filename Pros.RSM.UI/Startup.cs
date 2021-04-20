using System;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json.Serialization;
using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Models.ViewModels;
using Pros.RSM.Business.Services;
using Pros.RSM.Data.DBContext;
using Pros.RSM.UI.Middleware;
using FoolProof.Core;
using System.Security.Principal;
using System.Globalization;
using System.Collections.Generic;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.Options;
using System.Linq;
using Microsoft.Extensions.FileProviders;
using System.IO;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Http.Features;

namespace Pros.RSM.UI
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
            string conString = Configuration.GetConnectionString("RSMConnection");
            var optionBuilder = new DbContextOptionsBuilder<RSMContext>();
            services.AddDbContext<RSMContext>(options => options.UseSqlServer(conString, builder => builder.UseRowNumberForPaging()));
            //services.AddDbContext<RSMContext>(options => options.UseSqlServer(conString));

            services.Configure<CookiePolicyOptions>(options =>
            {
                // This lambda determines whether user consent for non-essential cookies is needed for a given request.
                options.CheckConsentNeeded = context => true;
                options.MinimumSameSitePolicy = SameSiteMode.None;
            });
            services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
     .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme,
         options =>
         {
             options.LoginPath = new PathString("/Login/Login/");
             options.LogoutPath = new PathString("/Login/Logout/");
             options.AccessDeniedPath = new PathString("/Account/Forbidden/");
         });




            //services.AddDbContext<RSM.Data.DBContext.RSMContext>();
            services.AddScoped<FactoryActivatedMiddleware>();
            services.AddScoped<ICompanyService, CompanyService>();
            services.AddScoped<ILoginService, LoginService>();
            services.AddScoped<ISharedService, SharedService>();
            services.AddScoped<IRentTypeService, RentTypeService>();
            services.AddScoped<IVehicleTypeService, VehicleTypeService>();
            services.AddScoped<IVehicleService, VehicleService>();
            services.AddScoped<ICustomerTypeService, CustomerTypeService>();
            services.AddScoped<ICustomerService, CustomerService>();
            services.AddScoped<IDesignationService, DesignationService>();
            services.AddScoped<IExpenseTypeService, ExpenseTypeService>();
            services.AddScoped<IExpenseService, ExpenseService>();
            services.AddScoped<ISiteService, SiteService>();
            services.AddScoped<ITripService, TripService>();
            services.AddScoped<IStaffService, StaffService>();
            services.AddScoped<ISelectListService, SelectListService>();
            services.AddScoped<IReportService, ReportService>();
            services.AddScoped<IVehicleRentService, VehicleRentService>();
            services.AddScoped<IOtherChargeService, OtherChargeService>();
            services.AddScoped<ICustomerAccountService, CustomerAccountService>();
            services.AddScoped<IStaffAccountService, StaffAccountService>();
            services.AddScoped<IOtherAmountTypeService, OtherAmountTypeService>();
            services.AddScoped<IInvoiceMasterService, InvoiceMasterService>();
            services.AddScoped<IPrintInvoiceService, PrintInvoiceService>();
            services.AddScoped<IDailyCollectionService, DailyCollectionService>();
            services.AddScoped<IGSTMasterService, GSTMasterService>();
            services.AddScoped<IPurchaseInvoiceService, PurchaseInvoiceService>();
            services.AddScoped<ISupplierService, SupplierService>();
            services.AddScoped<ISupplierAccountService, SupplierAccountService>();
            services.AddScoped<IDashboardService, DashboardService>();
            services.AddMvc().SetCompatibilityVersion(CompatibilityVersion.Version_2_2);
            services.AddMvc().AddJsonOptions(options => options.SerializerSettings.ContractResolver = new DefaultContractResolver())
                .AddJsonOptions(options => {options.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;});
            services.AddMvc().AddNToastNotifyToastr();
            services.AddWebOptimizer();
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddTransient<IPrincipal>(
                provider => provider.GetService<IHttpContextAccessor>().HttpContext.User);


            var serviceProvider = services.BuildServiceProvider();
            var accessor = serviceProvider.GetService<IHttpContextAccessor>();
            DbConstants.SetHttpContextAccessor(accessor);

            //Supplier Unable to Save //*** PN Added on 20 Apr 2021
            services.Configure<FormOptions>(options => options.ValueCountLimit = 5000); // select your max limit

            Config.Register(services);
            AppDomain.CurrentDomain.SetPrincipalPolicy(PrincipalPolicy.UnauthenticatedPrincipal);
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
        {

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }


            app.UseAuthentication();

            app.UseFactoryActivatedMiddleware();
            app.UseHttpsRedirection();
            app.UseStaticFiles().
                UseStaticFiles(new StaticFileOptions()
                {
                    FileProvider = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "Templates")),
                    RequestPath = new PathString("/Templates")
                }).UseStaticFiles(new StaticFileOptions()
                {
                    FileProvider = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "UploadFiles")),
                    RequestPath = new PathString("/UploadFiles")
                });
            app.UseCookiePolicy();
            app.UseDeveloperExceptionPage();
            app.UseNToastNotify();
            app.UseMvc(routes =>
            {
                routes.MapRoute(
                    name: "default",
                    template: "{controller=Login}/{action=Index}/{id?}");
            });
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseWebOptimizer();
                app.UseExceptionHandler("/Home/Error");
            }



            var appSettings = Configuration.GetSection("AppSettings");

            //services.Configure<AppSettings>(appSettings);
            ReadAppSettings(appSettings);
        }

        private void ReadAppSettings(IConfiguration appSettings)
        {

            //_appSettings = appSettings.Value;
            AppSettings.SecurityKey = appSettings.GetSection("SecurityKey").Value;
            AppSettings.ActivationKey = appSettings.GetSection("ActivationKey").Value;
            AppSettings.TimeZone = appSettings.GetSection("TimeZone").Value;
            AppSettings.ActivationAPI = appSettings.GetSection("ActivationAPI").Value;
            AppSettings.Mode = Convert.ToByte(appSettings.GetSection("Mode").Value ?? "0");
           

        }



    }
}


