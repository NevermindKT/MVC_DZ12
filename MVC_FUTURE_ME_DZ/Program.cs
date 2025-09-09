using Microsoft.EntityFrameworkCore;
using MVC_FUTURE_ME_DZ.Data;
using MVC_FUTURE_ME_DZ.Models;
using MVC_FUTURE_ME_DZ.Services;

namespace MVC_FUTURE_ME_DZ
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews();
            builder.Services.AddHostedService<MailScheduleService>();
            builder.Services.Configure<SmtpSettings>(builder.Configuration.GetSection("Smtp"));
            builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            var app = builder.Build();

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Create}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
