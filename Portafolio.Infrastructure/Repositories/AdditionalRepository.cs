using Microsoft.EntityFrameworkCore;
using Portafolio.Application.DTOs;
using Portafolio.Application.Interfaces;
using Portafolio.Infrastructure.Persistence.Contexts;

namespace Portafolio.Infrastructure.Repositories
{
    public class AdditionalRepository(PortafolioDbContext context) : IAdditionalRepository
    {
        public async Task<List<AdditionalDto>> GetByProfileIdAsync(Guid profileId)
        {
            return await context.Additionals
                .AsNoTracking()
                .Where(x => x.ProfileId == profileId && x.IsActive)
                .OrderBy(x => x.Text)
                .Select(x => new AdditionalDto
                {
                    Text = x.Text,
                    Description = x.Description
                })
                .ToListAsync();
        }
    }
}
