using System;
using System.Collections.Generic;

namespace SmartIndustry.API.Models;

public partial class RelatorioClimaComparativo
{
    public string? Polo { get; set; }

    public DateTime? DataHora { get; set; }

    public double? HumMedia { get; set; }

    public double? TempMedia { get; set; }

    public double? HourlyTemperature2m { get; set; }

    public int? HourlyRelativeHumidity2m { get; set; }

    public double? DifAbsolutaTemp { get; set; }

    public double? DifHumAbsoluta { get; set; }

    public double? EsforcoClimatizacao { get; set; }
}
