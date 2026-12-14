using System;
using System.Collections.Generic;

namespace Portafolio.Infrastructure.Persistence.Entities;

public partial class StateProyect
{
    public Guid Id { get; set; }

    public string? Icon { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public short Position { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<Project> Projects { get; set; } = new List<Project>();
}
