using Microsoft.EntityFrameworkCore;
using Portafolio.Application.DTOs;
using Portafolio.Application.Interfaces;
using Portafolio.Infrastructure.Common;
using Portafolio.Infrastructure.Persistence.Contexts;

namespace Portafolio.Infrastructure.Repositories
{
    public class ExperienceRepository(PortafolioDbContext context) : IExperienceRepository
    {
        public async Task<List<ExperienceDto>> GetByProfileIdAsync(Guid profileId)
        {
            var experiences = await context.Experiences
                .AsNoTracking()
                .Where(x => x.ProfileId == profileId && x.IsActive)
                .OrderByDescending(x => x.StartDate)
                .Include(x => x.ExperienceSkills.Where(es => es.IsActive))
                .ThenInclude(es => es.Skill)
                .ToListAsync();

            return experiences
                .Select(x =>
                {
                    var experienceSkills = x.ExperienceSkills
                        .Where(es => es.IsActive && es.Skill.IsActive)
                        .ToList();

                    return new ExperienceDto
                    {
                        Company = x.Company,
                        Role = x.Role,
                        StartDate = x.StartDate.ToString("MMM yyyy").ToUpper(),
                        EndDate = x.EndDate.HasValue ? x.EndDate.Value.ToString("MMM yyyy").ToUpper() : string.Empty,
                        Responsibility = x.Responsibility,
                        Metric = x.Metric,
                        IsCollapse = x.IsCollapse,
                        Skills = SkillTreeBuilder.Build(
                            experienceSkills.Select(es => es.Skill),
                            experienceSkills.ToDictionary(es => es.SkillId, es => es.MonthsExperience)
                        )
                    };
                }).ToList();
        }
    }
}
