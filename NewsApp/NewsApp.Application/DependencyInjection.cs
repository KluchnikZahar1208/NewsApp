using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using NewsApp.Application.Interfaces;
using NewsApp.Application.Services;

namespace NewsApp.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection InjectApplicationLayer(this IServiceCollection services)
        {
            services.AddScoped<INewsService, NewsService>();
            services.AddScoped<IAuthService, AuthService>();
            return services;
        }
    }
}