using Microsoft.AspNetCore.Authentication.Cookies;
using System.Text;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.Configuration;
using log4net;
using log4net.Config;
using FypProject.Utility;
using FypProject.Database;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using FypProject.Hubs;
using AspNetCoreRateLimit;
using Microsoft.EntityFrameworkCore;
using FypProject.BackgroundServices;
using FypProject.Utility.ApplicationProgrammingInterface;
using FypProject.API;
using FypProject.Repositories.IRepository;
using FypProject.Repositories.Repository;
using System.Configuration;
using Humanizer.Configuration;

namespace FypProject
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        // appsetting.json
        public IConfiguration Configuration { get; }

        public void ConfigureServices(IServiceCollection services)
        {

            // Configure log4net
            LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType); // Initialize log4net
            XmlConfigurator.Configure(new System.IO.FileInfo("log4net.config")); // Read log4net configuration

            // Your other service registrations...

            services.AddLogging(builder =>
            {
                builder.ClearProviders(); // Clear existing logging providers
                builder.AddProvider(new Log4NetLoggerProvider("log4net.config")); // Use custom log4net provider
            });

            var MyAllowSpecificOrigins = "AllowSpecificOrigin";

            //services.Configure<ShemsEntity>(Configuration.GetSection("ShemsEntity"));

            services.AddDbContext<ProjectContext>(options =>
            options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection")));

            services.Configure<CookiePolicyOptions>(options =>
            {
                options.MinimumSameSitePolicy = SameSiteMode.Strict; // Enforce SameSite=Strict
                options.Secure = CookieSecurePolicy.Always; // Enforce Secure flag
            });


            services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.Cookie.SameSite = SameSiteMode.Strict;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // Secure flag
                options.Cookie.HttpOnly = true; // HttpOnly flag
                options.Cookie.Name = "UserIdentity";
                options.LoginPath = "/Account/Login"; // Set your login path here
                options.LogoutPath = "/Account/Logout"; // Set your logout path here

            });

            services.AddAntiforgery(options =>
            {
                options.Cookie.SameSite = SameSiteMode.Strict;
                //options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // Secure flag
                options.Cookie.HttpOnly = true; // HttpOnly flag
            });



            var key = Encoding.ASCII.GetBytes(Configuration["Jwt:Key"]);
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key)
                };
            });

            services.AddAuthorization();

            services.AddControllersWithViews(options =>
            {
                //options.Filters.Add<SessionTimeoutAttribute>();
            })
            .AddCookieTempDataProvider(options =>
            {
                options.Cookie.SameSite = SameSiteMode.Strict;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // Secure flag
                options.Cookie.HttpOnly = true; // HttpOnly flag
            });

            services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(2); // 30 minutes
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // Only send over HTTPS
                options.Cookie.HttpOnly = true; // Prevent client-side script access
                options.Cookie.SameSite = SameSiteMode.Strict; // Prevent CSRF attacks
                options.Cookie.IsEssential = true;
                options.Cookie.MaxAge = null; // Session cookie (deleted when browser is closed)
            });



            //services.AddSignalR();
            services.AddControllers().ConfigureApiBehaviorOptions(options =>
            {
                options.SuppressMapClientErrors = true;

            }).AddJsonOptions(option =>
            {
                option.JsonSerializerOptions.PropertyNamingPolicy = null;
            });


           services.AddSignalR()
           .AddHubOptions<FaceTerminalHub>(options =>
           {
               options.KeepAliveInterval = TimeSpan.FromHours(1); // Adjust as needed
           });

            

            services.AddDistributedMemoryCache();


            services.AddMvc();

            services.AddHttpContextAccessor();



            services.Configure<IISServerOptions>(options =>
            {
                options.MaxRequestBodySize = 4L * 1024 * 1024 * 1024; // 4 GB in bytes
            });

            services.Configure<FormOptions>(options =>
            {
                options.MultipartBodyLengthLimit = 4L * 1024 * 1024 * 1024; // 4GB
            });

            services.AddCors(options =>
            {
                options.AddPolicy("corspolicy", builder =>
                        builder.WithOrigins("*")
                               .AllowAnyHeader()
                               .AllowAnyMethod());
            });

            services.AddMemoryCache();

            // Load general rate limiting configuration from appsettings.json
            services.Configure<IpRateLimitOptions>(Configuration.GetSection("IpRateLimiting"));

            // Stores rate limit counters and IP rules in memory
            services.AddInMemoryRateLimiting();

            // Configuration (resolves dependencies, applies policies, etc.)
            services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();

            services.AddHttpClient();
            services.Configure<ShemsEntity>(Configuration.GetSection("ShemsEntity"));
            services.AddHostedService<UserPollingService>();

            services.AddScoped<IEmergencySystemSetup, EmergencySystemSetup>();
            services.AddScoped<IBuildingAreaSetup, BuildingAreaSetup>();
            services.AddScoped<IUserSetup, UserSetup>();
            services.AddEndpointsApiExplorer();
        }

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


            app.UseHttpsRedirection();

            app.UseStaticFiles();


            app.UseRouting();
            app.UseCookiePolicy();
            app.UseAuthentication();
            app.UseAuthorization();

            

            app.UseSession();

            app.UseCors("corspolicy");

            //app.Use(async (context, next) =>
            //{
            //    context.Response.Headers.Add("Content-Security-Policy",
            //        "default-src 'self'; script-src 'self'; style-src 'self';");
            //    await next();
            //});

            app.UseIpRateLimiting();

            //app.Use(async (context, next) =>
            //{
            //    context.Response.OnStarting(() =>
            //    {
            //        context.Response.Headers.Remove("Server");
            //        context.Response.Headers.Remove("X-Powered-By");
            //        var headers = context.Response.Headers;

            //        if (!headers.ContainsKey("X-Frame-Options"))
            //            headers.Add("X-Frame-Options", "DENY");

            //        if (!headers.ContainsKey("X-XSS-Protection"))
            //            headers.Add("X-XSS-Protection", "1; mode=block");

            //        if (!headers.ContainsKey("X-Content-Type-Options"))
            //            headers.Add("X-Content-Type-Options", "nosniff");

            //        if (!headers.ContainsKey("Referrer-Policy"))
            //            headers.Add("Referrer-Policy", "no-referrer");

            //        return Task.CompletedTask;

            //    });

            //    await next();
            //});

            app.UseEndpoints(endpoints =>
            {
                // Encrypted route pattern
                //endpoints.MapControllerRoute(
                //    name: "encryptedRoute",
                //    pattern: "{encryptedRoute}",
                //    defaults: new { controller = "Account", action = "HandleEncryptedRoute" });

                //endpoints.MapControllerRoute(
                //    name: "encryptedRoute",
                //    pattern: "{encryptedRoute}",
                //    defaults: new { controller = "EngageChat", action = "HandleEncryptedRoute" });


                // Default route pattern
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Account}/{action=Login}/{id?}");



                // If you're using SignalR for chat, keep this endpoint
                endpoints.MapHub<FaceTerminalHub>("/faceTerminalHub");

                //endpoints.MapFireDetectionEndpoints();

            });
        }
    }
}
