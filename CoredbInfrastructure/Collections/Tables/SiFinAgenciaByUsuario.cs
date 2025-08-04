using System;
using System.Collections.Generic;

namespace CoredbInfrastructure.Collections.Tables;

/// <summary>
/// Tabla de accesos de los usuarios a las agencias.
/// </summary>
public partial class SiFinAgenciaByUsuario
{
    /// <summary>
    /// Identificador del registro.
    /// </summary>
    public int IdAgenByUsu { get; set; }

    /// <summary>
    /// Identificador del usuario.
    /// </summary>
    public int? IdUsuAsig { get; set; }

    /// <summary>
    /// Identificador de la agencia asignada.
    /// </summary>
    public int? IdAgencia { get; set; }

    /// <summary>
    /// Indicador de agencia principal, el valor por defecto que se cargará.
    /// </summary>
    public bool? LPrincipal { get; set; }

    /// <summary>
    /// Identificador del usuario que registró.
    /// </summary>
    public int? IdUsuReg { get; set; }

    /// <summary>
    /// Fecha del sistema de registro.
    /// </summary>
    public DateOnly DFecReg { get; set; }

    /// <summary>
    /// Fecha y hora del servidor del registro.
    /// </summary>
    public DateTime DFecHoraReg { get; set; }

    /// <summary>
    /// Identificador del último usuario que realizó una modificación.
    /// </summary>
    public int? IdUsuMod { get; set; }

    /// <summary>
    /// Fecha del sistema de la última modificación.
    /// </summary>
    public DateOnly? DFecMod { get; set; }

    /// <summary>
    /// Fecha y hora del servidor de la última modificación.
    /// </summary>
    public DateTime? DFecHoraMod { get; set; }

    /// <summary>
    /// Indicador de vigencia del registro
    /// </summary>
    public bool LVigente { get; set; }
}
