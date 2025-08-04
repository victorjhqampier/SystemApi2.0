using System;
using System.Collections.Generic;

namespace CoredbInfrastructure.Collections.Tables;

/// <summary>
/// Agencias / Oficinas de la entidad
/// </summary>
public partial class SiFinAgencium
{
    /// <summary>
    /// Código de agencia - SI_FinAgencia
    /// </summary>
    public int IdAgencia { get; set; }

    /// <summary>
    /// Descripción de la agencia / oficina especial
    /// </summary>
    public string CNombreAge { get; set; } = null!;

    /// <summary>
    /// Código interno de la agencia
    /// </summary>
    public string? CNomCorto { get; set; }

    /// <summary>
    /// Código de Ubigeo - SI_FinUbigeo
    /// </summary>
    public int IdUbigeo { get; set; }

    /// <summary>
    /// Dirección de la agencia
    /// </summary>
    public string CDirección { get; set; } = null!;

    /// <summary>
    /// Referencia de la ubicación de la agencia
    /// </summary>
    public string? CRefDirec { get; set; }

    /// <summary>
    /// Número de teléfono de la agencia
    /// </summary>
    public string? CFono { get; set; }

    /// <summary>
    /// Indicador de vigencia del registro 1:vigente , 0:No vigente
    /// </summary>
    public bool? LEstado { get; set; }

    /// <summary>
    /// Código SBS asignado para la agencia
    /// </summary>
    public string? CCodSbs { get; set; }

    /// <summary>
    /// Tipo oficina - SI_FinTipoOficina
    /// </summary>
    public int IdTipoOficina { get; set; }

    /// <summary>
    /// Fecha de creación de la agencia
    /// </summary>
    public DateTime? DfechaCreacion { get; set; }

    /// <summary>
    /// Número de resolución que aprueba la apertura de la agencia
    /// </summary>
    public string? CNroResolucion { get; set; }

    /// <summary>
    /// Define el esquema de trabajo de la agencia: 1(Ventanilla - Caja pulmón - Bóveda) ó 2(Ventanilla - Bóveda)
    /// </summary>
    public int? IdTipEsquemaCaja { get; set; }

    /// <summary>
    /// SI_FinAgencia
    /// </summary>
    public int? NAnioResolucion { get; set; }

    /// <summary>
    /// si aplica giros en la oficina
    /// </summary>
    public bool? LAplicaGiros { get; set; }

    /// <summary>
    /// Identificador de la Categoría de Oficina
    /// </summary>
    public int? IdCategoria { get; set; }
}
