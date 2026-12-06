namespace Portafolio.Application.DTOs
{
    public class LearningDto
    {
        public string Content { get; set; } = string.Empty;
        public List<SkillDto> Skills { get; set; } = [];
    }
}
