namespace Portafolio.Application.DTOs
{
    public class CategorySkillDto
    {
        public string Category { get; set; } = string.Empty;
        public Int64 Position { get; set; } = 0;
        public List<SkillDto> Skills { get; set; } = [];
    }
}
