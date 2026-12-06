using Microsoft.Extensions.DependencyInjection;
using Portafolio.Application.Interfaces;
using Portafolio.Infrastructure.Repositories;

namespace Portafolio.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            services.AddScoped<IProfileRepository, ProfileRepository>();
            services.AddScoped<IContactRepository, ContactRepository>();
            services.AddScoped<IEducationRepository, EducationRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<IExperienceRepository, ExperienceRepository>();
            services.AddScoped<IProjectRepository, ProjectRepository>();
            services.AddScoped<ILearningRepository, LearningRepository>();
            services.AddScoped<IAdditionalRepository, AdditionalRepository>();

            return services;
        }
    }
}
