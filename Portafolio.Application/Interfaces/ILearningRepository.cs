using Portafolio.Application.DTOs;

namespace Portafolio.Application.Interfaces
{
    public interface ILearningRepository
    {
        Task<List<LearningDto>> GetByProfileIdAsync(Guid profileId);
    }
}
