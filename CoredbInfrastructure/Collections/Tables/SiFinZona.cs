using System;
using System.Collections.Generic;

namespace CoredbInfrastructure.Collections.Tables;

/// <summary>
/// Guarda las Zonas que Agrupan a las Oficinas Especiales o Agencias
/// </summary>
public partial class SiFinZona
{
    /// <summary>
    /// Identificador de la Zona
    /// </summary>
    public int IdZona { get; set; }

    /// <summary>
    /// Descripción de la zona
    /// </summary>
    public string CDesZona { get; set; } = null!;

    /// <summary>
    /// Indicador de vigencia del registro 1:vigente , 0:No vigente
    /// </summary>
    public bool? LVigente { get; set; }
}
