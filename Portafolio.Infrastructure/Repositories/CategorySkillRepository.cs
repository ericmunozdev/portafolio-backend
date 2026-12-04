using Microsoft.EntityFrameworkCore;
using Portafolio.Application.DTOs;
using Portafolio.Application.Interfaces;
using Portafolio.Infrastructure.Common;
using Portafolio.Infrastructure.Persistence.Contexts;

namespace Portafolio.Infrastructure.Repositories
{
    public class CategorySkillRepository(PortafolioDbContext context) : ICategorySkillRepository
    {
        public async Task<List<CategorySkillDto>> GetByProfileIdAsync(Guid profileId)
        {
            var categories = await context.SkillsCategories
                .AsNoTracking()
                .Where(x => x.ProfileId == profileId && x.IsActive)
                .Include(x => x.Skills.Where(s => s.IsActive))
                .ToListAsync();

            return categories
                .OrderBy(x => x.Position)
                .ThenBy(x => x.Name, CurriculumComparers.Spanish)
                .Select(x => new CategorySkillDto
                {
                    Category = x.Name,
                    Position = x.Position,
                    Skills = SkillTreeBuilder.Build(x.Skills)
                })
                .ToList();
        }
    }
}
