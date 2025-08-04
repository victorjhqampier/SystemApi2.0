using System;
using System.Collections.Generic;

namespace CoredbInfrastructure.Collections.Tables;

/// <summary>
/// Almacena perfiles asignados a personal
/// </summary>
public partial class SiFinPerfilByUsuario
{
    /// <summary>
    /// Identificador de registro
    /// </summary>
    public int IdPerfilUsu { get; set; }

    /// <summary>
    /// identificador Usuario - SI_FinPersonal
    /// </summary>
    public int IdUsuario { get; set; }

    /// <summary>
    /// Identificador de perfil
    /// </summary>
    public int IdPerfil { get; set; }

    /// <summary>
    /// Indicador de vigencia del registro 1:vigente , 0:No vigente
    /// </summary>
    public bool? Lvigente { get; set; }

    /// <summary>
    /// Indicador de si el perfil asignado es principal
    /// </summary>
    public bool? LPrincipal { get; set; }

    /// <summary>
    /// Fecha de inicio del perfil asignado a personal
    /// </summary>
    public DateOnly? DFecIni { get; set; }

    /// <summary>
    /// Fecha final del perfil asignado a personal
    /// </summary>
    public DateOnly? DFecFin { get; set; }

    /// <summary>
    /// Fecha de asignación del perfil
    /// </summary>
    public DateTime? DFechaReg { get; set; }

    /// <summary>
    /// Identificador de usuario que registra el asiento - SI_FinPersonal
    /// </summary>
    public int? IdUsuReg { get; set; }

    /// <summary>
    /// Fecha de modificación del registro
    /// </summary>
    public DateTime? DFechaMod { get; set; }

    /// <summary>
    /// Identificador de usuario que realiza modificación
    /// </summary>
    public int? IdUsuMod { get; set; }

    public virtual SiFinPerfil IdPerfilNavigation { get; set; } = null!;

    public virtual SiFinUsuario IdUsuarioNavigation { get; set; } = null!;
}
