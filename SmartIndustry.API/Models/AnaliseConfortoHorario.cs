using System;
using System.Collections.Generic;

namespace SmartIndustry.API.Models;

public partial class AnaliseConfortoHorario
{
    public string? Polo { get; set; }

    public DateTime? DataHora { get; set; }

    public double? MediaTemperatura { get; set; }

    public double? MediaHumidade { get; set; }

    public double? IndiceConforto { get; set; }

    public string? NivelConforto { get; set; }
}
