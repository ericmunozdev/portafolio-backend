namespace Portafolio.Application.DTOs
{
    public class SkillDto
    {
        public string? Icon { get; set; }

        public string? ShortName { get; set; }

        public string Name { get; set; } = string.Empty;

        public bool IsVisible { get; set; }

        public List<SkillDto> Children { get; set; } = [];
    }
}
