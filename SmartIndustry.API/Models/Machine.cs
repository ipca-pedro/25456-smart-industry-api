using System;
using System.Collections.Generic;

namespace SmartIndustry.API.Models;

public partial class Machine
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Type { get; set; }

    public string? Location { get; set; }

    public string? Status { get; set; }

    public decimal? Minthreshold { get; set; }

    public decimal? Maxthreshold { get; set; }

    public virtual ICollection<Livetelemetry> Livetelemetries { get; set; } = new List<Livetelemetry>();
}
