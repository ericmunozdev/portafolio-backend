using Portafolio.Application.DTOs;

namespace Portafolio.Application.Interfaces
{
    public interface IProjectRepository
    {
        Task<List<ProjectDto>> GetByProfileIdAsync(Guid profileId);
    }
}
