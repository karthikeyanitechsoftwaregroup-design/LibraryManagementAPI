using LibraryManagementAPI.Interface;
using LibraryManagementAPI.Repositories;
using LibraryManagementAPI.Repository;
using LibraryManagementAPI.Middleware;
using NLog;
using NLog.Web;

var logger = LogManager
    .Setup()
    .LoadConfigurationFromAppSettings()
    .GetCurrentClassLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    // Remove default Microsoft loggers
    builder.Logging.ClearProviders();

    // Use NLog
    builder.Host.UseNLog();

    // Controllers & API behavior
    builder.Services.AddControllers()
        .ConfigureApiBehaviorOptions(options =>
        {
            options.SuppressModelStateInvalidFilter = true;
        });

    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();

    // Dependency Injection
    builder.Services.AddScoped<IBook, BookRepository>();
    builder.Services.AddScoped<ITracking, TrackingRepository>();
    builder.Services.AddScoped<IValidateUser, ValidateUserRepository>();

    var app = builder.Build();

    // Swagger
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    // Middleware pipeline (ORDER MATTERS)
    app.UseHttpsRedirection();

    // ✅ CUSTOM LOGGING MIDDLEWARE
    app.UseMiddleware<RequestLoggingMiddleware>();

    app.UseAuthorization();

    app.MapControllers();

    logger.Info("Library Management API started successfully");

    app.Run();
}
catch (Exception ex)
{
    logger.Error(ex, "Application stopped due to exception");
    throw;
}
finally
{
    LogManager.Shutdown();
}
