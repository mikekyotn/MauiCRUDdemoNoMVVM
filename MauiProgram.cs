using MauiCRUDdemoNoMVVM.Models;
using Microsoft.Extensions.Logging;
using MauiCRUDdemoNoMVVM.Data;
using Microsoft.EntityFrameworkCore;

namespace MauiCRUDdemoNoMVVM
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });
            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddDbContext<UserDataContext>(options =>
            {
                options.UseSqlite("Data Source=user.db"); //can also use the filepath if recommended
            });

#if DEBUG
    		builder.Logging.AddDebug();
#endif
            //Add dataseeding here before BUILDING. So make a variable that builds and adds
            //the seeding data and then return the variable of the built application with data.

            var app = builder.Build();
            using(var scope = app.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<UserDataContext>();
                context.Database.EnsureCreated();
                if(!context.Users.Any())
                {
                    context.Users.AddRange(
                        new Models.User { Name = "Alice" },
                        new Models.User { Name = "Bob" },
                        new Models.User { Name = "Charlie" }
                        );
                    context.SaveChanges();
                }

            }

            //return builder.Build();
            return app;
        }
    }
}
