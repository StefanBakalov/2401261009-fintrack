using FinTrack.Web.Data;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Http.Resilience;
using Polly;


namespace FinTrack.Web
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.LoginPath = "/Auth/Login";
                options.AccessDeniedPath = "/Auth/AccessDenied";
                options.ExpireTimeSpan = TimeSpan.FromDays(7);
            });

            builder.Services.AddControllersWithViews();

            builder.Services.AddDbContext<AppDbContext>(opt =>
                opt.UseNpgsql(builder.Configuration.GetConnectionString("Default"))
                   .UseSnakeCaseNamingConvention());

            builder.Services.AddHttpClient<FinTrack.Web.Services.External.CoinGeckoClient>();
            builder.Services.AddHttpClient<FinTrack.Web.Services.External.FinnhubClient>();
            builder.Services.AddScoped<FinTrack.Web.Services.External.PriceUpdateService>();
            builder.Services.AddHttpClient<FinTrack.Web.Services.Ai.GeminiClient>()
    .AddResilienceHandler("GeminiRetryPolicy", builder =>
    {
        // Configure exponential backoff with jitter
        builder.AddRetry(new HttpRetryStrategyOptions
        {
            // Retry up to 3 times
            MaxRetryAttempts = 3,

            // Use Exponential Backoff (e.g., 1s, 2s, 4s)
            BackoffType = DelayBackoffType.Exponential,

            // Add random Jitter to prevent "thundering herd" issues
            UseJitter = true,

            // Only retry on 503 (Service Unavailable) and 429 (Too Many Requests)
            ShouldHandle = new PredicateBuilder<HttpResponseMessage>()
                .Handle<HttpRequestException>()
                .HandleResult(response => response.StatusCode == System.Net.HttpStatusCode.ServiceUnavailable ||
                                          response.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
        });
    });
            builder.Services.AddScoped<FinTrack.Web.Services.Ai.FinancialSnapshotBuilder>();

            var app = builder.Build(); 

            using (var scope = app.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                await DbSeeder.SeedAsync(context);
            }

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}