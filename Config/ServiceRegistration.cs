using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using AssignmentOne.CQRS.Handler;
// using AssignmentOne.CQRS.Command;
using AssignmentOne.Database;
using AssignmentOne.Interfaces;
// using AssignmentOne.Models;
using AssignmentOne.Repositories;
using AssignmentOne.Services;
using MediatR;

namespace AssignmentOne.Config;
public class ServiceRegistration
{
    public void OnLoad(IServiceCollection services, IConfiguration configuration)
    {
        AddDatabase(services, configuration);
        ServiceOnLoad(services);
        SwaggerOnLoad(services);
    }

    private void AddDatabase(IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration["ConnectionStrings:LocalDb"];

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(
                    connectionString,
                    sqlOptions => sqlOptions.EnableRetryOnFailure()
                )
                .LogTo(Console.WriteLine, LogLevel.Information)
        );
    }

    private void ServiceOnLoad(IServiceCollection services)
    {
        services.AddControllers();
        services.AddEndpointsApiExplorer();
        
        services.AddMediatR(typeof(CreateCommandHandler).Assembly);

        // Category bindings
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<ICategoryServices, CategoryServices>();
        services.AddScoped<CreateCommandHandler>();
        services.AddScoped<GetAllCategoryHandler>();

        // Example: test model bindings
        // services.AddScoped(typeof(ICategoryRepository<Category>),
        // typeof(CategoryRepository));
        // services.AddScoped<ICategoryServices, CategoryServices>();
        // services.AddScoped<CreateCategoryCommand>();
    }

    private void SwaggerOnLoad(IServiceCollection services)
    {
        services.AddSwaggerGen(c =>
        {
            c.AddSecurityDefinition("ApiKey", new OpenApiSecurityScheme
            {
                Description = "The API key to access API",
                Type = SecuritySchemeType.ApiKey,
                Name = "x-api-key",
                In = ParameterLocation.Header,
                Scheme = "ApiKeyScheme"
            });

            var scheme = new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "ApiKeyScheme"
                },
                In = ParameterLocation.Header
            };

            var requirement = new OpenApiSecurityRequirement
            {
                { scheme, new List<string>() }
            };

            c.AddSecurityRequirement(requirement);
        });
    }
}