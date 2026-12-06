using Microsoft.EntityFrameworkCore;
using Portafolio.Application.DTOs;
using Portafolio.Application.Interfaces;
using Portafolio.Infrastructure.Common;
using Portafolio.Infrastructure.Persistence.Contexts;

namespace Portafolio.Infrastructure.Repositories
{
    public class CategoryRepository(PortafolioDbContext context) : ICategoryRepository
    {
        public async Task<List<CategoryDto>> GetByProfileIdAsync(Guid profileId)
        {
            var categories = await context.Categories
                .AsNoTracking()
                .Where(x => x.ProfileId == profileId && x.IsActive)
                .Include(x => x.Skills.Where(s => s.IsActive))
                .ToListAsync();

            return categories
                .OrderBy(x => x.Position)
                .ThenBy(x => x.Name, CurriculumComparers.Spanish)
                .Select(x => new CategoryDto
                {
                    Name = x.Name,
                    Position = x.Position,
                    Skills = SkillTreeBuilder.Build(x.Skills)
                })
                .ToList();
        }
    }
}
