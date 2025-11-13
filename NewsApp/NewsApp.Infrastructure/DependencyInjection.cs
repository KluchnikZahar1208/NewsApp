using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NewsApp.Application.Interfaces;
using NewsApp.Infrastructure.Persistence;
using NewsApp.Infrastructure.Repositories;
using NewsApp.Infrastructure.Services;

namespace NewsApp.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection InjectInfrastructureLayer(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

            services.AddScoped<INewsRepository, NewsRepository>();
            services.AddScoped<INewsTranslationRepository, NewsTranslationRepository>();
            services.AddHttpClient<ITranslationService, OllamaTranslationService>();

            return services;
        }
    }
}