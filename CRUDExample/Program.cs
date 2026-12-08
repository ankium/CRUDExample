using ServiceContracts;
using Services;
using Microsoft.EntityFrameworkCore;
using Entities;
using RepositoryContracts;
using Repositories;
using Serilog;
using Serilog.AspNetCore;
using Microsoft.AspNetCore.Mvc;
using CRUDExample.Filters.ActionFilters;
using Microsoft.Extensions.Logging.Abstractions;


// 阶段 1：引导 Logger，用于捕获 Host 构建前的启动异常
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning) // 减少框架噪音
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    Log.Information("Starting web application");

    var builder = WebApplication.CreateBuilder(args);

    // 阶段 2：接入完整 Logger，从 appsettings.json 和 DI 读取配置
    builder.Host.UseSerilog((context, services, configuration) => configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext());

    builder.Services.AddControllersWithViews(options =>
    {
        // Add global action filter for response headers
        options.Filters.Add(new TypeFilterAttribute(typeof(ResponseHeaderActionFilter))
        {
            Arguments = new object[] { "My-Key-From-Global", "My-Value-From-Global", 2 },
            Order = 2
        });

        //var filter = new ResponseHeaderActionFilter(
        //    NullLogger<ResponseHeaderActionFilter>.Instance,
        //    "My-Key-From-Global",
        //    "My-Value-From-Global",
        //    2
        //);
        //options.Filters.Add(filter);
    });

    // Use dependency injection to register services and repositories
    builder.Services.AddScoped<ICountriesService, CountriesService>();
    builder.Services.AddScoped<IPersonsService, PersonsService>();
    builder.Services.AddScoped<ICountriesRepository, CountriesRepository>();
    builder.Services.AddScoped<IPersonsRepository, PersonsRepository>();
    builder.Services.AddTransient<PersonsListActionFilter>();

    // Add DbContext with SQL Server provider
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
    {
        options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
    });

    builder.Services.AddHttpLogging(options =>
    {
        options.LoggingFields = Microsoft.AspNetCore.HttpLogging.HttpLoggingFields.RequestProperties | Microsoft.AspNetCore.HttpLogging.HttpLoggingFields.ResponsePropertiesAndHeaders;
    });

    var app = builder.Build();

    if (app.Environment.IsDevelopment())
    {
        app.UseDeveloperExceptionPage();
    }

    if (builder.Environment.IsEnvironment("Test") == false)
    {
        Rotativa.AspNetCore.RotativaConfiguration.Setup(builder.Environment.WebRootPath, "Rotativa");
    }

    app.UseHttpLogging();
    app.UseStaticFiles();
    // 启用结构化 HTTP 请求日志中间件（建议放在 UseRouting 之前）
    app.UseSerilogRequestLogging();
    app.UseRouting();
    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
    return 1; // 返回非零退出码表示异常终止
}
finally
{
    // 确保所有缓冲的日志在进程退出前被写入 Sink
    await Log.CloseAndFlushAsync();
}
return 0;

// Make the auto-generated Program accessible programmatically
public partial class Program { }
