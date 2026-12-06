using Portafolio.Application.DTOs;
using Portafolio.Infrastructure.Persistence.Entities;

namespace Portafolio.Infrastructure.Common
{
    public static class SkillTreeBuilder
    {
        public static List<SkillDto> Build(IEnumerable<Skill> skills)
        {
            var skillList = skills.ToList();
            return Build(skillList, null);
        }

        private static List<SkillDto> Build(IReadOnlyCollection<Skill> skills, Guid? fatherId)
        {
            return skills
                .Where(s => s.FatherId == fatherId)
                .OrderBy(s => s.Name, CurriculumComparers.Spanish)
                .Select(s => BuildNode(skills, s))
                .ToList();
        }

        private static SkillDto BuildNode(IReadOnlyCollection<Skill> skills, Skill skill)
        {
            return new SkillDto
            {
                Icon = skill.Icon,
                ShortName = skill.ShortName,
                Name = skill.Name,
                IsVisible = skill.IsVisible,
                Children = Build(skills, skill.Id)
            };
        }
    }
}
