using Microsoft.EntityFrameworkCore;
using Portafolio.Application.DTOs;
using Portafolio.Application.Interfaces;
using Portafolio.Infrastructure.Common;
using Portafolio.Infrastructure.Persistence.Contexts;

namespace Portafolio.Infrastructure.Repositories
{
    public class LearningSkillRepository(PortafolioDbContext context) : ILearningSkillRepository
    {
        public async Task<List<LearningSkillDto>> GetByProfileIdAsync(Guid profileId)
        {
            var learnings = await context.Learnings
                .AsNoTracking()
                .Where(x => x.ProfileId == profileId && x.IsActive)
                .Include(x => x.LearningSkills.Where(ls => ls.IsActive))
                .ThenInclude(ls => ls.Skill)
                .ToListAsync();

            return learnings
                .Select(x => new LearningSkillDto
                {
                    Learning = x.Content,
                    Skills = SkillTreeBuilder.Build(
                        x.LearningSkills.Where(ls => ls.Skill.IsActive).Select(ls => ls.Skill)
                    )
                }).ToList();
        }
    }
}
