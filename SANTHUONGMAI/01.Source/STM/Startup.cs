using BSS;
using STM.Attributes;
using STM.Configurations;
using STM.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using tusdotnet;
using tusdotnet.Helpers;
using tusdotnet.Interfaces;
using tusdotnet.Models;
using tusdotnet.Models.Configuration;
using tusdotnet.Models.Expiration;
using tusdotnet.Stores;

namespace STM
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
            //ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            services.AddCors();
            services.AddTransient(
                typeof(Lazy<>),
                typeof(LazilyResolved<>));

            services.AddControllers().AddNewtonsoftJson(options =>
            {
                options.UseCamelCasing(true);
                options.SerializerSettings.DateTimeZoneHandling = Newtonsoft.Json.DateTimeZoneHandling.Local;
                options.SerializerSettings.NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore;
            });
            services.AddControllers(options => options.OutputFormatters.RemoveType<HttpNoContentOutputFormatter>()).AddNewtonsoftJson(options =>
            {
                options.UseMemberCasing();
                options.SerializerSettings.Converters.Add(new StringEnumConverter());
                options.SerializerSettings.NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore;
            });
            services.AddControllers().AddJsonOptions(opts => opts.JsonSerializerOptions.PropertyNamingPolicy = null);

            services.ConfigureServices();
            services.AddRazorPages(options =>
            {
                options.Conventions
                    .AddPageApplicationModelConvention("/StreamedSingleFileUploadDb",
                        model =>
                        {
                            model.Filters.Add(
                                new GenerateAntiforgeryTokenCookieAttribute());
                            model.Filters.Add(
                                new DisableFormValueModelBindingAttribute());
                        });
                options.Conventions
                    .AddPageApplicationModelConvention("/StreamedSingleFileUploadPhysical",
                        model =>
                        {
                            model.Filters.Add(
                                new GenerateAntiforgeryTokenCookieAttribute());
                            model.Filters.Add(
                                new DisableFormValueModelBindingAttribute());
                        });
            });

            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "STM API", Version = "v1" });
                try
                {
                    var filePath = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                    c.IncludeXmlComments(filePath, includeControllerXmlComments: true);

                }
                catch (Exception)
                {
                    var filePath = $"..\\{Assembly.GetExecutingAssembly().GetName().Name}\\01.Source\\{Assembly.GetExecutingAssembly().GetName().Name}\\bin\\Debug\\net5.0\\{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                    c.IncludeXmlComments(filePath, includeControllerXmlComments: true);
                }

                c.AddSecurityDefinition("Authorization", new OpenApiSecurityScheme
                {
                    Description = "JWT containing userid claim",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey
                });
                var security =
                    new OpenApiSecurityRequirement
                    {
                        {
                            new OpenApiSecurityScheme
                            {
                                Reference = new OpenApiReference
                                {
                                    Id = "Authorization",
                                    Type = ReferenceType.SecurityScheme
                                },
                                UnresolvedReference = true
                            },
                            new List<string>()
                        }
                    };

                c.AddSecurityRequirement(security);
            });
            services.Configure<KestrelServerOptions>(options =>
            {
                options.AllowSynchronousIO = true;
                options.Limits.MaxRequestBodySize = 30000000;
                options.Limits.MaxConcurrentConnections = null;
            });
            services.Configure<IISServerOptions>(options =>
            {
                options.AllowSynchronousIO = true;
                options.MaxRequestBodySize = 30000000;
            });
            services.Configure<ApiBehaviorOptions>(options =>
            {
                options.SuppressModelStateInvalidFilter = true;
            });
            services.AddSignalR();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            //app.Use((context, next) =>
            //{
            //    // Default limit was changed some time ago. Should work by setting MaxRequestBodySize to null using ConfigureKestrel but this does not seem to work for IISExpress.
            //    // Source: https://github.com/aspnet/Announcements/issues/267
            //    context.Features.Get<IHttpMaxRequestBodySizeFeature>().MaxRequestBodySize = 1024 * 1024;
            //    return next.Invoke();
            //});

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            app.UseSwagger();
            app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "SANTHUONGMAI v1"));
            app.Use((context, next) =>
            {
                context.Request.EnableBuffering();
                return next();
            });
#pragma warning disable CS1998 // Async method lacks 'await' operators and will run synchronously
            app.UseStatusCodePages(async context =>
            {
                var code = context.HttpContext.Response.StatusCode;
                //if (code != 200 && code != 404) Ultils.AddErrorLog($"[HTTP CODE] {code}: {context.HttpContext.Request.Path}");
                if (code != 200)
                {
                    var content = $"[HTTP CODE] {code}: {context.HttpContext.Request.Path}. {context.HttpContext.Request.Method}";
                    content += $".Body: {context.HttpContext.Request.Body}. IP: {Ultils.GetClientIpAddress(context.HttpContext)}";
                    if(code != 404 ) Ultils.AddErrorLog(content);
                }
            });
#pragma warning restore CS1998 // Async method lacks 'await' operators and will run synchronously

            app.UseHttpsRedirection();
            // global cors policy
            app.UseCors(x => x
                .AllowAnyMethod()
                .AllowAnyHeader()
                .SetIsOriginAllowed(origin => true) // allow any origin
                .AllowCredentials() // allow credentials
                .WithExposedHeaders(CorsHelper.GetExposedHeaders()));

            app.UseTus(async httpContext => new DefaultTusConfiguration
            {
                Store = new TusDiskStore(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Resources", "UploadPDF")),
                UrlPath = "/api/uploadfile/files",
                Events = new Events
                {
                    OnFileCompleteAsync = async eventContext =>
                    {
                        Ultils.AddActivityLog($"OnFileCompleteAsync: {eventContext.FileId}");
                        Ultils.UploadFileOnComplete(eventContext);
                    },
                    OnDeleteCompleteAsync = async eventContext =>
                    {
                        Ultils.AddActivityLog($"OnDeleteCompleteAsync: {eventContext.FileId}");
                    }
                },
                Expiration = new SlidingExpiration(TimeSpan.FromMinutes(1)),
            });
            app.UseRouting();
            app.UseWebSockets();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
        private class LazilyResolved<T> : Lazy<T>
        {
            public LazilyResolved(IServiceProvider serviceProvider)
                : base(serviceProvider.GetRequiredService<T>)
            {
            }
        }
    }
}
