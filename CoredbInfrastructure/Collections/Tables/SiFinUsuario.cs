using System;
using System.Collections.Generic;

namespace CoredbInfrastructure.Collections.Tables;

/// <summary>
/// Guarda a los Usuarios del Sistema 
/// </summary>
public partial class SiFinUsuario
{
    /// <summary>
    /// identificador Usuario - SI_FinPersonal
    /// </summary>
    public int IdUsuario { get; set; }

    /// <summary>
    /// Identificador del Código de Cliente - SI_FinCliente
    /// </summary>
    public int? IdCli { get; set; }

    /// <summary>
    /// Identificador del Cargo -  SI_FinCargoPersonal
    /// </summary>
    public int? IdCargo { get; set; }

    /// <summary>
    /// Usuario de Acceso al Sistema 
    /// </summary>
    public string? CWinUser { get; set; }

    /// <summary>
    /// Código de agencia - SI_FinAgencia
    /// </summary>
    public int? IdAgencia { get; set; }

    /// <summary>
    /// Indicador si Cambio o no Realizo el Cambio de Contraseña
    /// </summary>
    public bool LChangePass { get; set; }

    /// <summary>
    /// Identificador del Tipo de Contrato del Personal - SI_FinTipContratoPers
    /// </summary>
    public int? IdTipContrato { get; set; }

    /// <summary>
    /// Descripción del Régimen de Pensiones al que esta Sujeto el Usuario
    /// </summary>
    public string? CRegPensiones { get; set; }

    /// <summary>
    /// Guarda la Fecha de Inicio de Pensiones 
    /// </summary>
    public DateTime? DInicioPensiones { get; set; }

    /// <summary>
    /// Guarda el Numero de Cuenta donde se le Depositan el Salario 
    /// </summary>
    public string? CCtaSalario { get; set; }

    /// <summary>
    /// Código Autogenerado 
    /// </summary>
    public string? CAutogenerado { get; set; }

    /// <summary>
    /// Identificador del Grupo Sanguíneo del Usuario 
    /// </summary>
    public int? IdGrupSanguineo { get; set; }

    /// <summary>
    /// Indicador de vigencia del registro 1:vigente , 0:No vigente
    /// </summary>
    public bool? LVigente { get; set; }

    /// <summary>
    /// Identificador del Área donde Trabaja el Usuario 
    /// </summary>
    public int? IdArea { get; set; }

    /// <summary>
    /// Guarda el Numero de Cuenta donde se Deposita el CTS al Usuario
    /// </summary>
    public string? CNroCuentaCts { get; set; }

    /// <summary>
    /// Identificador de la Relación Laboral - SI_FINRelacLaboral
    /// </summary>
    public int? IdRelacionLab { get; set; }

    /// <summary>
    /// Identificador del Tipo de Régimen al que Esta Sujeto el Usuario -  SI_FinTipoRegimenPensionario
    /// </summary>
    public int? IdTipoRegimen { get; set; }

    /// <summary>
    /// Identificador del Tipo de Régimen Pensionario -  SI_FinRegimenPensionario
    /// </summary>
    public int? IdRegimenPens { get; set; }

    /// <summary>
    /// Identificador de la Esq. De Comisión del AFP
    /// </summary>
    public int? IdEsqComAfp { get; set; }

    /// <summary>
    /// Identificador del Establecimiento  -  SI_FinEstablecimiento
    /// </summary>
    public int? IdEstablecimiento { get; set; }

    /// <summary>
    /// Indicador si el Usuario Tiene Alguna Discapacidad 
    /// </summary>
    public bool? LDiscapacidad { get; set; }

    /// <summary>
    /// Identificador del Tipo de Contrato por el Tiempo 
    /// </summary>
    public int? IdTipoContratoTiempo { get; set; }

    /// <summary>
    /// Identificación de la Ocupación del Personal - SI_FinOcupacion
    /// </summary>
    public int? IdOcupacionPers { get; set; }

    /// <summary>
    /// Indicador del Salario Institucional Propia
    /// </summary>
    public bool? LDepSalarioIntsPropia { get; set; }

    /// <summary>
    /// Indicador del Departamento de CTS de la Institución Propia 
    /// </summary>
    public bool? LDepCtsintsPropia { get; set; }

    /// <summary>
    /// Identificador de la Institución donde se Deposita el Salario
    /// </summary>
    public int? IdInstFinSalario { get; set; }

    /// <summary>
    /// Identificador de la Institución donde se Deposita el CTS
    /// </summary>
    public int? IdInstFinCts { get; set; }

    /// <summary>
    /// Guarda la Fecha de Registro del Usuario
    /// </summary>
    public DateTime? DFechaReg { get; set; }

    /// <summary>
    /// identificador Usuario - SI_FinPersonal
    /// </summary>
    public int? IdUsuarioReg { get; set; }

    /// <summary>
    /// Fecha de Modificación del Registro del Usuario
    /// </summary>
    public DateTime? DFechaMod { get; set; }

    /// <summary>
    /// identificador Usuario - SI_FinPersonal
    /// </summary>
    public int? IdUsuarioMod { get; set; }

    /// <summary>
    /// Email institucional.
    /// </summary>
    public string? CEmailInst { get; set; }

    /// <summary>
    /// Código de la categoría interna por cada cargo
    /// </summary>
    public int? IdCategoria { get; set; }

    /// <summary>
    /// Indica usuario tiene autonomía de aprobación: 1:tiene; 0: no tiene 
    /// </summary>
    public bool? LTieneAutonomiaAprobacion { get; set; }

    /// <summary>
    /// Fecha de Vigencia de Autonomía
    /// </summary>
    public DateOnly? DFechaVencAutonomia { get; set; }

    /// <summary>
    /// Número de teléfono o celular del personal
    /// </summary>
    public string? CTelCelPer { get; set; }

    public virtual ICollection<SiFinPerfilByUsuario> SiFinPerfilByUsuarios { get; set; } = new List<SiFinPerfilByUsuario>();
}
