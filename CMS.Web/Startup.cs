using Ardalis.ListStartupServices;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Features;
using CMS.Core.Interfaces.Services;
using CMS.Core.Interfaces.Services.Messages;
using CMS.Core.Interfaces.Services.QuanLyChung;
using CMS.Core.Services;
using CMS.Core.Services.Email;
using CMS.Core.Services.Messages;
using CMS.Core.Services.QuanLyChung;
using CMS.Infrastructure;
using CMS.Infrastructure.Data;
using CMS.Infrastructure.DomainEvents;
using CMS.Infrastructure.Logging;
using CMS.Infrastructure.Services;
using CMS.Web.Filters;
using CMS.Web.HealthChecks;
using CMS.Web.Helper;
using CMS.Web.Hubs;
using Hangfire;
using Hangfire.SqlServer;
using Microsoft.ApplicationInsights.AspNetCore.Extensions;
using Microsoft.ApplicationInsights.Extensibility;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using Plex.Api;
using Plex.Api.Api;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mime;
using System.Reflection;

namespace CMS.Web
{
    public class Startup
    {
        private IServiceCollection _services;
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        public IServiceProvider ConfigureDevelopmentServices(IServiceCollection services)
        {
            // use in-memory database
            //ConfigureInMemoryDatabases(services);

            // use real database
            return ConfigureProductionServices(services);
        }

        private void ConfigureInMemoryDatabases(IServiceCollection services)
        {
            // use in-memory database
            services.AddDbContext<AppDbContext>(c =>
                c.UseInMemoryDatabase("dbCMS_Admission"));

            ConfigureServices(services);
        }

        public IServiceProvider ConfigureProductionServices(IServiceCollection services)
        {
            // Add database
            services.AddDbContext(Configuration.GetConnectionString("AppConnection"));
            services.AddDbContext<AppDbContext>(c =>
                c.UseSqlServer(Configuration.GetConnectionString("AppConnection")));

            ConfigureServices(services);

            return ContainerSetup.InitializeWeb(Assembly.GetExecutingAssembly(), services);
        }



        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            ConfigureCookieSettings(services);

            CreateIdentityIfNotCreated(services, Configuration);

            services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();
            services.AddScoped(typeof(IAppLogger<>), typeof(LoggerAdapter<>));
            services.AddTransient<IEmailSender, DefaultEmailSender>();
            services.AddSingleton<IBackgroundJob, DefaultBackgroundJob>();
            services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
            services.AddScoped<IQueuedEmailService, QueuedEmailService>();
            services.AddScoped<IEmailAccountService, EmailAccountService>();
            services.AddScoped<INewtonsoft, NewtonsoftService>();
            //
            services.AddScoped<IHocVienService, HocVienService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IKhoaHocService, KhoaHocService>();
            services.AddScoped<IMonHocService, MonHocService>();
            services.AddScoped<IChiTietMonHocService, ChiTietMonHocService>();
            services.AddScoped<IBaiTapService, BaiTapService>();
            services.AddScoped<ILamBaiTapService, LamBaiTapService>();
            services.AddScoped<IDangKyHocService, DangKyHocService>();
            services.AddScoped<ITruongDaiHocService, TruongDaiHocService>();
            services.AddScoped<ITinhThanhService, TinhThanhService>();
            services.AddScoped<IQuanHuyenService, QuanHuyenService>();
            services.AddScoped<IXaPhuongService, XaPhuongService>();
            services.AddScoped<ILichHocService, LichHocService>();
            services.AddScoped<IFileUploadService, FileUploadService>();
            services.AddScoped<IVideoPlayerService, VideoPlayerService>();
            services.AddScoped<IKhoaMonHocService, KhoaMonHocService>();
            services.AddScoped<IThongTinService, ThongTinService>();
            services.AddScoped<IMucThongTinService, MucThongTinService>();
            services.AddScoped<ILoaiHocLieuService, LoaiHocLieuService>();
            services.AddScoped<IHocLieuChiTietMonService, HocLieuChiTietMonService>();
            services.AddScoped<IVideoBaiGiangService, VideoBaiGiangService>();
            services.AddScoped<ITrungTamService, TrungTamService>();
            services.AddScoped<IDotTuyenSinhService, DotTuyenSinhService>();
            services.AddScoped<ILopHocService, LopHocService>();
            services.AddScoped<IDangHocService, DangHocService>();
            services.AddScoped<ITrangThaiService, TrangThaiService>();
            services.AddScoped<ITrangThaiHocVienService, TrangThaiHocVienService>();
            services.AddScoped<ILyDoThamGiaService, LyDoThamGiaService>();
            services.AddScoped<ITuongTacService, TuongTacService>();
            services.AddScoped<ITaiKhoanMXHService, TaiKhoanMXHService>();
            services.AddScoped<IBaiVietMXHService, BaiVietMXHService>();
            services.AddScoped<IBinhLuanBaiVietMXHService, BinhLuanBaiVietMXHService>();
            services.AddScoped<ICamXucBaiVietMXHService, CamXucBaiVietMXHService>();
            services.AddScoped<ICamXucBinhLuanMXHService, CamXucBinhLuanMXHService>();
            services.AddScoped<IChatBotService, ChatBotService>();
            services.AddScoped<IChatBotFeedBackService, ChatBotFeedBackService>();
            services.AddScoped<IDanhGiaHocVienService, DanhGiaHocVienService>();
            services.AddScoped<IDanhGiaLamBaiTapService, DanhGiaLamBaiTapService>();
            services.AddScoped<IThiDauService, ThiDauService>();
            services.AddScoped<IBaiDauService, BaiDauService>();
            services.AddScoped<IBaiLamService, BaiLamService>();
            services.AddScoped<IThanhVienThamGiaTournament, ThanhVienThamGiaService>();
            services.AddScoped<ICapDoBaiDauService, CapDoBaiDauService>();
            services.AddScoped<IBaiThiDauService, BaiThiDauService>();

            

            services.AddCors();

            services.AddCors(x => x.AddPolicy("corsGlobalPolicy", builder =>
            {
                builder.WithOrigins("http://localhost:8080", "http://127.0.0.1:5173")
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials();
            }));
            // Add memory cache services
            services.AddMemoryCache();

            services.Configure<FormOptions>(options =>
            {
                options.MultipartBodyLengthLimit = 1048576000;
                options.MultipartBoundaryLengthLimit = 99;
                options.BufferBodyLengthLimit = 1048576000;
            }); // 1024MB (1GB)
            services.AddRouting();

            // Add Hangfire services.
            services.AddHangfire(configuration => configuration
                .SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
                .UseSimpleAssemblyNameTypeSerializer()
                .UseRecommendedSerializerSettings()
                .UseSqlServerStorage(Configuration.GetConnectionString("AppConnection"),
                    new SqlServerStorageOptions
                    {
                        CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
                        SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
                        QueuePollInterval = TimeSpan.Zero,
                        UseRecommendedIsolationLevel = true,
                        UsePageLocksOnDequeue = true,
                        DisableGlobalLocks = true,
                        JobExpirationCheckInterval = TimeSpan.FromSeconds(3)
                    }));

            // Add the processing server as IHostedService
            services.AddHangfireServer();
            GlobalJobFilters.Filters.Add(new ProlongExpirationTimeAttribute());

            services.AddMvc()
                 .AddJsonOptions(options =>
                 {
                     options.JsonSerializerOptions.IgnoreNullValues = true;
                 })
                .SetCompatibilityVersion(CompatibilityVersion.Version_3_0);

            services.AddHttpContextAccessor();
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "My API", Version = "v1" });
            });

            services.AddHealthChecks()
                .AddCheck<HomePageHealthCheck>("home_page_health_check")
                .AddCheck<ApiHealthCheck>("api_health_check");
            // connect vue app - middleware  
            services.AddSpaStaticFiles(options => options.RootPath = "ClientApp/dist");

            services.Configure<ServiceConfig>(config =>
            {
                config.Services = new List<ServiceDescriptor>(services);

                config.Path = "/allservices";
            });

            _services = services; // used to debug registered services
            ApplicationInsightsServiceOptions options = new ApplicationInsightsServiceOptions();
            options.EnableDependencyTrackingTelemetryModule = false;
            services.AddApplicationInsightsTelemetry(options);
            //services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddSingleton<ITelemetryInitializer, TelemetryEnrichment>();
            #region Plex Client
            // Create Client Options
            var apiOptions = new ClientOptions
            {
                ApplicationName = "Insight HVIT Api",
                DeviceName = "Api",
                ClientId = new Guid("8010f26f-06ba-43f6-9dbb-3f2ffe8dc2e3"),
                Version = "1.0.0",
            };

            // Create DI Provider
            services.AddLogging();
            services.AddSingleton(apiOptions);
            services.AddSingleton<IPlexClient, PlexClient>();
            services.AddSingleton<IApiService, ApiService>();
            services.AddSingleton<IPlexRequestsHttpClient, PlexRequestsHttpClient>();
            #endregion
        }

        private static void CreateIdentityIfNotCreated(IServiceCollection services, IConfiguration configuration)
        {
            var sp = services.BuildServiceProvider();
            using (var scope = sp.CreateScope())
            {
                var existingUserManager = scope.ServiceProvider
                    .GetService<UserManager<ApplicationUser>>();
                if (existingUserManager == null)
                {
                    services.AddIdentity<ApplicationUser, ApplicationRole>()
                        .AddDefaultUI()
                        .AddEntityFrameworkStores<AppDbContext>()
                                        .AddDefaultTokenProviders();
                    services.AddAuthentication()
                        .AddFacebook(facebookOptions =>
                        {
                            facebookOptions.AppId = "3212430115702751";
                            facebookOptions.AppSecret = "9951f4f474a8758da420057ed72e366f";
                        })
                        .AddGoogle(options =>
                        {
                            options.ClientId = "119234687899-jehs8rilu7jjqr6o97rv2015dpjvn3kl.apps.googleusercontent.com";
                            options.ClientSecret = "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";
                        });
                }
            }
            services.AddRazorPages()
                .AddRazorRuntimeCompilation();

            services.AddSignalR()
            .AddJsonProtocol(options =>
            {
                options.PayloadSerializerOptions.IgnoreNullValues = true;
            });
            services.Configure<IdentityOptions>(options =>
            {
                // Password settings.
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
                options.Password.RequiredLength = 6;
                options.Password.RequiredUniqueChars = 1;

                // Lockout settings.
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.AllowedForNewUsers = true;

                // User settings.
                options.SignIn.RequireConfirmedAccount = false;
                options.User.AllowedUserNameCharacters =
                "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
                options.User.RequireUniqueEmail = true;
            });
        }

        private static void ConfigureCookieSettings(IServiceCollection services)
        {
            services.Configure<CookiePolicyOptions>(options =>
            {
                // This lambda determines whether user consent for non-essential cookies is needed for a given request.
                options.CheckConsentNeeded = context => true;
                options.MinimumSameSitePolicy = SameSiteMode.None;
            });
            services.ConfigureApplicationCookie(options =>
            {
                // Cookie settings
                options.LoginPath = "/Identity/Account/Login";
                options.LogoutPath = "/Identity/Account/Logout";
                options.AccessDeniedPath = "/Identity/Account/AccessDenied";
                options.SlidingExpiration = true;
                options.Cookie.HttpOnly = true;
                options.ExpireTimeSpan = TimeSpan.FromDays(99.0);
                options.Cookie = new CookieBuilder
                {
                    IsEssential = true // required for auth to work without explicit user consent; adjust to suit your privacy policy
                };
            });
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            app.UseHealthChecks("/health",
                new HealthCheckOptions
                {
                    ResponseWriter = async (context, report) =>
                    {
                        var result = JsonConvert.SerializeObject(
                            new
                            {
                                status = report.Status.ToString(),
                                errors = report.Entries.Select(e => new
                                {
                                    key = e.Key,
                                    value = Enum.GetName(typeof(HealthStatus), e.Value.Status)
                                })
                            });
                        context.Response.ContentType = MediaTypeNames.Application.Json;
                        await context.Response.WriteAsync(result);
                    }
                });
            if (env.EnvironmentName == "Development")
            {
                app.UseDeveloperExceptionPage();
                app.UseShowAllServicesMiddleware();
                app.UseFakeAuthentication();
            }
            else
            {
                app.UseDeveloperExceptionPage();
                app.UseShowAllServicesMiddleware();
                app.UseDatabaseErrorPage();
                //app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }
            //var options = new RewriteOptions()
            //                    .AddIISUrlRewrite(env.ContentRootFileProvider, "IISUrlRewrite.xml");
            //app.UseRewriter(options);
            app.UseCors("corsGlobalPolicy");
            app.UseHttpsRedirection();
            app.UseCookiePolicy();
            app.UseAuthentication();

            //// Enable middleware to serve generated Swagger as a JSON endpoint.
            //app.UseSwagger();

            //// Enable middleware to serve swagger-ui (HTML, JS, CSS, etc.), specifying the Swagger JSON endpoint.
            //app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1"));

            app.UseRouting();
            app.UseStaticFiles();
            app.UseDefaultFiles();
            app.UseAuthorization();
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                   name: "areaRoute",
                   pattern: "{area:exists}/{controller}/{action}",
                   defaults: new { action = "Index" });

                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller}/{action}/{id?}",
                    defaults: new { controller = "App", action = "Index" });

                endpoints.MapControllerRoute(
                    name: "api",
                    pattern: "{controller}/{id?}");

                endpoints.MapHealthChecks("/healthcheck");
                endpoints.MapRazorPages();
                endpoints.MapHub<ChatHub>("/chathub");
            });
            //app.UseSpa(spa =>
            //{
            //    // To learn more about options for serving an Angular SPA from ASP.NET Core,
            //    // see https://go.microsoft.com/fwlink/?linkid=864501

            //    spa.Options.SourcePath = "ClientApp";

            //    if (env.EnvironmentName == "Development")
            //    {
            //        spa.UseVueDevelopmentServer();
            //    }
            //});
        }
    }
}
