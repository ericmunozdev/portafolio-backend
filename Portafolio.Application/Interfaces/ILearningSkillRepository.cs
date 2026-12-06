using Portafolio.Application.DTOs;

namespace Portafolio.Application.Interfaces
{
    public interface ILearningSkillRepository
    {
        Task<List<LearningSkillDto>> GetByProfileIdAsync(Guid profileId);
    }
}
