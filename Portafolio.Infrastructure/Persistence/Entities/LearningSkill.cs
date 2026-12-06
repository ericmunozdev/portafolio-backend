using System;
using System.Collections.Generic;

namespace Portafolio.Infrastructure.Persistence.Entities;

public partial class LearningSkill
{
    public Guid Id { get; set; }

    public Guid LearningId { get; set; }

    public Guid SkillId { get; set; }

    public bool IsActive { get; set; }

    public virtual Learning Learning { get; set; } = null!;

    public virtual Skill Skill { get; set; } = null!;
}
