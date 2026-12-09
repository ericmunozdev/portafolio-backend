using Portafolio.Application.DTOs;
using Portafolio.Infrastructure.Persistence.Entities;

namespace Portafolio.Infrastructure.Common
{
    public static class SkillTreeBuilder
    {
        public static List<SkillDto> Build(IEnumerable<Skill> skills)
        {
            return Build(skills, new Dictionary<Guid, short>());
        }

        public static List<SkillDto> Build(
            IEnumerable<Skill> skills,
            IReadOnlyDictionary<Guid, short> monthsExperience)
        {
            var skillList = skills.ToList();
            return Build(skillList, null, monthsExperience);
        }

        private static List<SkillDto> Build(
            IReadOnlyCollection<Skill> skills,
            Guid? fatherId,
            IReadOnlyDictionary<Guid, short> monthsExperience)
        {
            return skills
                .Where(s => s.FatherId == fatherId)
                .OrderBy(s => s.Name, CurriculumComparers.Spanish)
                .Select(s => BuildNode(skills, s, monthsExperience))
                .ToList();
        }

        private static SkillDto BuildNode(
            IReadOnlyCollection<Skill> skills,
            Skill skill,
            IReadOnlyDictionary<Guid, short> monthsExperience)
        {
            return new SkillDto
            {
                Id = skill.Id,
                Icon = skill.Icon,
                ShortName = skill.ShortName,
                Name = skill.Name,
                IsVisible = skill.IsVisible,
                MonthsExperience = monthsExperience.TryGetValue(skill.Id, out var months) ? months : (short)0,
                Children = Build(skills, skill.Id, monthsExperience)
            };
        }
    }
}
