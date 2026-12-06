using Portafolio.Application.DTOs;

namespace Portafolio.Application.Interfaces
{
    public interface ICategoryRepository
    {
        Task<List<CategoryDto>> GetByProfileIdAsync(Guid profileId);
    }
}
