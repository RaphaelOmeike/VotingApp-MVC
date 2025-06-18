using Microsoft.Extensions.DependencyInjection;
using SurveyHustler.Infrastructure.Persistence.Contexts;
using SurveyHustler.Infrastructure.Persistence.Interceptors;

namespace SurveyHustler.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
        {
            services.AddSingleton<SoftDeleteInterceptor>();

            return services;
        }
    }
}
