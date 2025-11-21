using System;
using System.Collections.Generic;

namespace SmartIndustry.API.Models;

public partial class AnaliseEstabilidadeTurno
{
    public string? Polo { get; set; }

    public string? Turno { get; set; }

    public string? Responsavel { get; set; }

    public double? InstabilidadeTurno { get; set; }

    public string? NivelRiscoInstabilidade { get; set; }
}
