using System;
using System.Collections.Generic;

namespace CoredbInfrastructure.Collections.Tables;

/// <summary>
/// Tabla para registrar Geolocalización de una Agencia.
/// </summary>
public partial class SiFinAgenciaGeolocalizacion
{
    /// <summary>
    /// Identificador de AgenciaGeolocalización.
    /// </summary>
    public int IdAgenciaGeolocalizacion { get; set; }

    /// <summary>
    /// Identificador de Agencia [SI_FinAgencia].
    /// </summary>
    public int IdAgencia { get; set; }

    /// <summary>
    /// Identificador de Geolocalización [SI_FinGeolocalizacion].
    /// </summary>
    public int IdGeolocalizacion { get; set; }

    /// <summary>
    /// Fecha de Registro.
    /// </summary>
    public DateTime? DFechaRegistro { get; set; }

    /// <summary>
    /// Identificador de Usuario Registro [SI_FinUsuario].
    /// </summary>
    public int? IdUsuario { get; set; }

    /// <summary>
    /// Indicador de vigencia del registro 1:vigente , 0:No vigente.
    /// </summary>
    public bool? LVigente { get; set; }
}
