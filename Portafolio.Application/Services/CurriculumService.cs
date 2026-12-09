using Portafolio.Application.Interfaces;
using Portafolio.Application.DTOs;

namespace Portafolio.Application.Services
{
    public class CurriculumService(
        IProfileRepository profileRepository,
        IContactRepository contactRepository,
        IEducationRepository educationRepository,
        ICategoryRepository categoryRepository,
        IExperienceRepository experienceRepository,
        IProjectRepository projectRepository,
        ILearningRepository learningRepository,
        IAdditionalRepository additionalRepository
        ) : ICurriculumService
    {

        public async Task<CurriculumDto?> GetAsync()
        {
            var profile = await profileRepository.GetFirstAsync();
            if (profile == null)
            {
                return null;
            }

            return await BuildCurriculumAsync(profile);
        }

        public async Task<CurriculumDto?> GetByIdAsync(Guid id)
        {
            var profile = await profileRepository.GetByIdAsync(id);
            if (profile == null)
            {
                return null;
            }

            return await BuildCurriculumAsync(profile);
        }

        private async Task<CurriculumDto> BuildCurriculumAsync(ProfileDto profile)
        {
            var id = profile.Id;

            var contact = await contactRepository.GetByProfileIdAsync(id);
            var education = await educationRepository.GetByProfileIdAsync(id);
            var category = await categoryRepository.GetByProfileIdAsync(id);
            var experience = await experienceRepository.GetByProfileIdAsync(id);
            var project = await projectRepository.GetByProfileIdAsync(id);
            var learning = await learningRepository.GetByProfileIdAsync(id);
            var additional = await additionalRepository.GetByProfileIdAsync(id);
            UpdateMonths(category, experience, project);

            return new CurriculumDto
            {
                Profile = profile,
                Contact = contact,
                Education = education,
                Category = category,
                Experience = experience,
                Project = project,
                Learning = learning,
                Additional = additional
            };
        }

        private static void UpdateMonths(
            List<CategoryDto> categories,
            List<ExperienceDto> experiences,
            List<ProjectDto> projects)
        {
            var sumMonthsBySkill = experiences
                .SelectMany(x => FlattenSkills(x.Skills))
                .Concat(projects.SelectMany(x => FlattenSkills(x.Skills)))
                .GroupBy(x => x.Id)
                .ToDictionary(
                    group => group.Key,
                    group => group.Sum(skill => skill.MonthsExperience)
                );

            foreach (var skill in categories.SelectMany(x => FlattenSkills(x.Skills)))
            {
                skill.MonthsExperience = sumMonthsBySkill.TryGetValue(skill.Id, out var total) ? total : 0;
            }
        }

        private static IEnumerable<SkillDto> FlattenSkills(IEnumerable<SkillDto> skills)
        {
            foreach (var skill in skills)
            {
                yield return skill;

                foreach (var child in FlattenSkills(skill.Children))
                {
                    yield return child;
                }
            }
        }
    }
}
