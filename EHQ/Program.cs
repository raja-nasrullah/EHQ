using EHQ.Data;

namespace EHQ
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // 1. SERVICES
            builder.Services.AddControllersWithViews();
            builder.Services.AddSingleton<ApplicationDbContext>();

            // CORS Policy - Allows React to communicate with .NET
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("MyReactAppPolicy", policy =>
                {
                    policy.WithOrigins("http://localhost:5000") // Check if your React uses 3000 or 5173
                          .AllowAnyHeader()
                          .AllowAnyMethod()
                          .AllowCredentials(); // Important for Sessions
                });
            });

            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            var app = builder.Build();

            // 2. MIDDLEWARE PIPELINE (Order is critical!)
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting(); // 1st: Routing

            app.UseCors("MyReactAppPolicy"); // 2nd: CORS (After Routing, before Auth)

            app.UseSession(); // 3rd: Session
            app.UseAuthorization(); // 4th: Auth

            // 3. MAPPING
            app.MapControllers();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run(); // Only ONE app.Run() at the very end!
        }
    }
}