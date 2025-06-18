using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Scrutor;
using Serilog;
using SurveyHustler.API;
using SurveyHustler.API.Extensions;
using SurveyHustler.API.Middleware;
using SurveyHustler.Application;
using SurveyHustler.Domain.Entities;
using SurveyHustler.Infrastructure;
using SurveyHustler.Infrastructure.Identity.Seeds;
using SurveyHustler.Infrastructure.Persistence.Contexts;
using SurveyHustler.Infrastructure.Persistence.Interceptors;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog((context, loggerConfig) => loggerConfig.ReadFrom.Configuration(context.Configuration));

builder.Services.AddSwaggerGenWithAuth();

builder.Services.AddApplication()
            .AddInfrastructureServices()
            .AddPresentation();

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string not found");

//builder.Services.AddDbContext<ApplicationDbContext>(options =>
//    options.UseSqlServer(connectionString));

builder.Services.AddDbContext<ApplicationDbContext>(
                (sp, options) => options
                    .UseMySQL(connectionString)
                    .AddInterceptors(
                        sp.GetRequiredService<SoftDeleteInterceptor>()));
builder
    .Services
    .Scan(
        selector => selector
            .FromAssemblies(
                SurveyHustler.Application.AssemblyReference.Assembly,
                SurveyHustler.Infrastructure.AssemblyReference.Assembly)
            .AddClasses(false)
            .UsingRegistrationStrategy(RegistrationStrategy.Skip)
            .AsMatchingInterface()
            .WithScopedLifetime());

builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

builder.Services.AddAuthorization();

builder.Services.AddEndpoints(Assembly.GetExecutingAssembly());
//builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


WebApplication app = builder.Build();

app.MapEndpoints();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var loggerFactory = services.GetRequiredService<ILoggerFactory>();
    try
    {
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

        await DefaultRoles.SeedAsync(userManager, roleManager);
        await DefaultSuperAdmin.SeedAsync(userManager, roleManager);
        await DefaultBasicUser.SeedAsync(userManager, roleManager);
        Log.Information("Finished Seeding Default Data");
        Log.Information("Application Starting");
    }
    catch (Exception ex)
    {
        Log.Warning(ex, "An error occurred seeding the DB");
    }
    finally
    {
        Log.CloseAndFlush();
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwaggerWithUi();
    //app.MapOpenApi();
}

app.UseRequestContextLogging();

app.UseSerilogRequestLogging();

//app.UseHttpsRedirection();
app.UseExceptionHandler();

app.UseAuthentication();
app.UseAuthorization();

//app.MapControllers();

app.Run();
