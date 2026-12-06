namespace Portafolio.Application.DTOs
{
    public class CategoryDto
    {
        public string Name { get; set; } = string.Empty;
        public Int64 Position { get; set; } = 0;
        public List<SkillDto> Skills { get; set; } = [];
    }
}
