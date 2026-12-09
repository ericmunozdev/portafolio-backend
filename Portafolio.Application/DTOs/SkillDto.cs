using System.Text.Json.Serialization;

namespace Portafolio.Application.DTOs
{
    public class SkillDto
    {
        [JsonIgnore]
        public Guid Id { get; set; }

        public string? Icon { get; set; }

        public string? ShortName { get; set; }

        public string Name { get; set; } = string.Empty;

        public bool IsVisible { get; set; }

        public int MonthsExperience { get; set; }

        public List<SkillDto> Children { get; set; } = [];
    }
}
