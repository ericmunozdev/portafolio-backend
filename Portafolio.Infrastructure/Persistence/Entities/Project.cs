using System;
using System.Collections.Generic;

namespace Portafolio.Infrastructure.Persistence.Entities;

public partial class Project
{
    public Guid Id { get; set; }

    public Guid ProfileId { get; set; }

    public Guid StateProyectId { get; set; }

    public string? Icon { get; set; }

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string? WebsiteUrl { get; set; }

    public string? RepositoryUrl { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; }

    public virtual Profile Profile { get; set; } = null!;

    public virtual ICollection<ProjectSkill> ProjectSkills { get; set; } = new List<ProjectSkill>();

    public virtual StateProyect StateProyect { get; set; } = null!;
}
