using FocusBot.Data;
using FocusBot.Modules.User.Models;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Serilog.Events;
using Serilog.Sinks.MSSqlServer;

namespace FocusBot.Common;

public static class DependencyInjection
{
    public static void AddSerilog(this WebApplicationBuilder builder)
    {
        var log = new LoggerConfiguration()
            .WriteTo.MSSqlServer(
                connectionString: builder.Configuration.GetConnectionString(nameof(MainContext)),
                sinkOptions: new MSSqlServerSinkOptions
                {
                    TableName = "Logs",
                    AutoCreateSqlTable = true
                },
                restrictedToMinimumLevel: LogEventLevel.Warning
            ).CreateLogger();

        builder.Services.AddSerilog(log);
        builder.Host.UseSerilog();
    }

    public static void AddWebApp(this WebApplicationBuilder builder)
    {
        builder.Services.AddRazorPages().AddRazorRuntimeCompilation();
        builder.Services.AddControllers();

        builder.Services.AddDbContext<MainContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("MainContext")));

        builder.Services.AddDefaultIdentity<IdentityUserCustom>(options => options.SignIn.RequireConfirmedAccount = true)
            .AddEntityFrameworkStores<MainContext>();
    }
}