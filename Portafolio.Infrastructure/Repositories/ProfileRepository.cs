using Microsoft.EntityFrameworkCore;
using Portafolio.Application.DTOs;
using Portafolio.Application.Interfaces;
using Portafolio.Infrastructure.Persistence.Contexts;
using Portafolio.Infrastructure.Persistence.Entities;

namespace Portafolio.Infrastructure.Repositories
{
    public class ProfileRepository(PortafolioDbContext context) : IProfileRepository
    {
        public async Task<ProfileDto?> GetByIdAsync(Guid id)
        {
            return await ToDto(context.Profiles
                    .AsNoTracking()
                    .Where(x => x.Id == id && x.IsActive))
                .FirstOrDefaultAsync();
        }

        public async Task<ProfileDto?> GetFirstAsync()
        {
            return await ToDto(context.Profiles
                    .AsNoTracking()
                    .Where(x => x.IsActive)
                    .OrderBy(x => x.CreatedAt)
                    .ThenBy(x => x.Id))
                .FirstOrDefaultAsync();
        }

        private static IQueryable<ProfileDto> ToDto(IQueryable<Profile> profiles)
        {
            return profiles.Select(x => new ProfileDto
            {
                Id = x.Id,
                WebTitle = x.WebTitle,
                FullName = x.FullName,
                WorkPosition = x.WorkPosition,
                Presentation = x.Presentation,
                ShortBio = x.ShortBio
            });
        }
    }
}
