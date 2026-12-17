using Microsoft.EntityFrameworkCore;
using Portafolio.Application.DTOs;
using Portafolio.Application.Interfaces;
using Portafolio.Infrastructure.Common;
using Portafolio.Infrastructure.Persistence.Contexts;

namespace Portafolio.Infrastructure.Repositories
{
    public class ProjectRepository(PortafolioDbContext context) : IProjectRepository
    {
        public async Task<List<ProjectDto>> GetByProfileIdAsync(Guid profileId)
        {
            var projects = await context.Projects
                .AsNoTracking()
                .Where(x => x.ProfileId == profileId && x.IsActive)
                .Include(x => x.StateProyect)
                .Include(x => x.ProjectSkills.Where(ps => ps.IsActive))
                .ThenInclude(ps => ps.Skill)
                .OrderBy(x => x.StateProyect.Position)
                .ThenBy(x => x.Title)
                .ToListAsync();

            return projects
                .Select(x =>
                {
                    var projectSkills = x.ProjectSkills
                        .Where(ps => ps.IsActive && ps.Skill.IsActive)
                        .ToList();

                    return new ProjectDto
                    {
                        StateCode = x.StateProyect.Code,
                        StateName = x.StateProyect.Name,
                        StatePosition = x.StateProyect.Position,
                        Icon = x.Icon,
                        Title = x.Title,
                        Description = x.Description,
                        WebsiteUrl = x.WebsiteUrl,
                        RepositoryUrl = x.RepositoryUrl,
                        Skills = SkillTreeBuilder.Build(
                            projectSkills.Select(ps => ps.Skill),
                            projectSkills.ToDictionary(ps => ps.SkillId, ps => ps.MonthsExperience)
                        )
                    };
                }).ToList();
        }
    }
}
