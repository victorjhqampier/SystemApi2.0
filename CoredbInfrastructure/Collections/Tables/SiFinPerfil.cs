using System;
using System.Collections.Generic;

namespace CoredbInfrastructure.Collections.Tables;

/// <summary>
/// Almacena Perfil al que pertenece usuario
/// </summary>
public partial class SiFinPerfil
{
    /// <summary>
    /// Identificador de perfil
    /// </summary>
    public int IdPerfil { get; set; }

    /// <summary>
    /// Nombre del perfil
    /// </summary>
    public string? CPerfil { get; set; }

    /// <summary>
    /// Descripción de perfil
    /// </summary>
    public string? CDescripcion { get; set; }

    /// <summary>
    /// Indicador de vigencia del registro 1:vigente , 0:No vigente
    /// </summary>
    public bool? LVigente { get; set; }

    /// <summary>
    /// Identificador de uso de limite de cobertura 1:si, 0: no
    /// </summary>
    public bool? LLimCobertura { get; set; }

    public virtual ICollection<SiFinPerfilByUsuario> SiFinPerfilByUsuarios { get; set; } = new List<SiFinPerfilByUsuario>();
}
