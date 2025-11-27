using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using WebAPI.Interfaces;
using WebAPI.Models;
using WebAPI.Services;
using WebAPI.Utilities;

namespace WebAPI
{
    public class Startup
    {
        public IHostingEnvironment Environment { get; set; }
        public IConfiguration Configuration { get; }
        public Startup(IHostingEnvironment env)
        {
            Environment = env;
            Configuration = new ConfigurationBuilder()
                .SetBasePath(env.ContentRootPath)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddEnvironmentVariables()
                .Build();
        }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddMvc().SetCompatibilityVersion(CompatibilityVersion.Version_2_2);

            services.AddDbContext<AmdDBContext>(options =>
            options.UseSqlServer(Configuration.GetConnectionString("AmdConnection")));

            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IAutoService, AutoService>();
            services.AddScoped<ILookupService, LookupService>();
            services.AddScoped<IPaymentService, PaymentService>();
            services.AddScoped<IAttachmentService, AttachmentService>();
            services.AddScoped<IAutoImagesService, AutoImagesService>();
            services.AddScoped<IContainersService, ContainersService>();
            services.AddScoped<IClientService, ClientService>();
            services.AddScoped<IContainerImagesService, ContainerImagesService>();
            services.AddScoped<IResourcesService, ResourcesService>();

            services.AddCors(o => o.AddPolicy("Farouq", builder =>
            {
                builder.AllowAnyOrigin()
                       .AllowAnyMethod()
                       .AllowAnyHeader();
            }));

            services.AddMvc().AddJsonOptions(options => options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore);

            SharedSettings.Attachmentspath = Configuration.GetValue<string>("Attachmentspath");
            SharedSettings.EnResourcesPath = Configuration.GetValue<string>("EnResourcesPath");
            SharedSettings.ArResourcesPath = Configuration.GetValue<string>("ArResourcesPath");

            SharedSettings.JwtExpireDays = Configuration.GetValue<string>("JwtExpireDays");
            SharedSettings.Secret = Configuration.GetValue<string>("Secret");

            var key = Encoding.ASCII.GetBytes(SharedSettings.Secret);
            JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();
            services
                .AddAuthentication(Options =>
                {
                    Options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    Options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
                    Options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(x =>
                {
                    x.RequireHttpsMetadata = false;
                    x.SaveToken = true;
                    x.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(key),
                        ValidateIssuer = false,
                        ValidateAudience = false,
                        ClockSkew = TimeSpan.Zero
                    };
                });

            services.AddHttpContextAccessor();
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
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseCors("Farouq");
            app.UseAuthentication();
            app.UseHttpsRedirection();
            app.UseMvc();
            app.Use(async (ctx, next) =>
            {
                await next();
                if (ctx.Response.StatusCode == 204)
                {
                    ctx.Response.ContentLength = 0;
                }
            });
        }
    }
}
