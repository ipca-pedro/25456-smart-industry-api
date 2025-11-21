using System;
using System.Collections.Generic;

namespace SmartIndustry.API.Models;

public partial class Livetelemetry
{
    public long Id { get; set; }

    public int? Machineid { get; set; }

    public decimal Value { get; set; }

    public DateTime? Recordedat { get; set; }

    public virtual Machine? Machine { get; set; }
}
