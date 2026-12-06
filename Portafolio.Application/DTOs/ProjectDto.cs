namespace Portafolio.Application.DTOs
{
    public class ProjectDto
    {
        public string Content { get; set; } = string.Empty;
        public List<SkillDto> Skills { get; set; } = [];
    }
}
