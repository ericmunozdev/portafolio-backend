namespace Portafolio.Application.DTOs
{
    public class ProjectDto
    {
        public string? StateIcon { get; set; }

        public string StateCode { get; set; } = string.Empty;

        public string StateName { get; set; } = string.Empty;

        public short StatePosition { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string? WebsiteUrl { get; set; }

        public string? RepositoryUrl { get; set; }

        public List<SkillDto> Skills { get; set; } = [];
    }
}
