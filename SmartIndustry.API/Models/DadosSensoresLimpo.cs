using System;
using System.Collections.Generic;

namespace SmartIndustry.API.Models;

public partial class DadosSensoresLimpo
{
    public string? Id { get; set; }

    public string? Sensor { get; set; }

    public string? Tipo { get; set; }

    public string? Polo { get; set; }

    public double? Valor { get; set; }

    public string? Unidade { get; set; }

    public string? Validação { get; set; }

    public DateTime? DataHora { get; set; }

    public string? DiaSemana { get; set; }

    public string? Turno { get; set; }

    public string? Responsavel { get; set; }
}
