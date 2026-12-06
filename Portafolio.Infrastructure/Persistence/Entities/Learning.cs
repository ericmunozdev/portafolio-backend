using System;
using System.Collections.Generic;

namespace Portafolio.Infrastructure.Persistence.Entities;

public partial class Learning
{
    public Guid Id { get; set; }

    public Guid ProfileId { get; set; }

    public string Content { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; }

    public virtual ICollection<LearningSkill> LearningSkills { get; set; } = new List<LearningSkill>();

    public virtual Profile Profile { get; set; } = null!;
}
