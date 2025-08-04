using System;
using System.Collections.Generic;

namespace CoredbInfrastructure.Collections.Tables;

/// <summary>
/// Registra detalle de deposito CTS
/// </summary>
public partial class SiFinZonaAgencium
{
    /// <summary>
    /// identificador de agencia - SI_FinAgencia
    /// </summary>
    public int IdZonaAge { get; set; }

    /// <summary>
    /// Código de agencia - SI_FinAgencia
    /// </summary>
    public int? IdAgencia { get; set; }

    /// <summary>
    /// Identificador de zona de agencia
    /// </summary>
    public int? IdZona { get; set; }

    /// <summary>
    /// Indicador de vigencia del registro 1:vigente , 0:No vigente
    /// </summary>
    public bool? LVigente { get; set; }
}
