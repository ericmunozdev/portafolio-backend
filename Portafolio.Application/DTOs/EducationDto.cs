namespace Portafolio.Application.DTOs
{
    public class EducationDto
    {
        public string Title { get; set; } = string.Empty;

        public string Institution { get; set; } = string.Empty;

        public short? GraduationYear { get; set; }

        public bool IsCertification { get; set; }

        public bool IsHighlighted { get; set; }
    }
}
