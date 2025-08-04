using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CoredbInfrastructure.Collections.Tables;

public partial class EntityFrameworkContext : DbContext
{
    public EntityFrameworkContext()
    {
    }

    public EntityFrameworkContext(DbContextOptions<EntityFrameworkContext> options)
        : base(options)
    {
    }

    public virtual DbSet<SiFinAgenciaByUsuario> SiFinAgenciaByUsuarios { get; set; }

    public virtual DbSet<SiFinAgenciaGeolocalizacion> SiFinAgenciaGeolocalizacions { get; set; }

    public virtual DbSet<SiFinAgencium> SiFinAgencia { get; set; }

    public virtual DbSet<SiFinPerfil> SiFinPerfils { get; set; }

    public virtual DbSet<SiFinPerfilByUsuario> SiFinPerfilByUsuarios { get; set; }

    public virtual DbSet<SiFinUsuario> SiFinUsuarios { get; set; }

    public virtual DbSet<SiFinZona> SiFinZonas { get; set; }

    public virtual DbSet<SiFinZonaAgencium> SiFinZonaAgencia { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SiFinAgenciaByUsuario>(entity =>
        {
            entity.HasKey(e => e.IdAgenByUsu).HasName("PK__SI_FinAg__DD0FE72894A6D528");

            entity.ToTable("SI_FinAgenciaByUsuario", tb => tb.HasComment("Tabla de accesos de los usuarios a las agencias."));

            entity.Property(e => e.IdAgenByUsu)
                .HasComment("Identificador del registro.")
                .HasColumnName("idAgenByUsu");
            entity.Property(e => e.DFecHoraMod)
                .HasComment("Fecha y hora del servidor de la última modificación.")
                .HasColumnType("datetime")
                .HasColumnName("dFecHoraMod");
            entity.Property(e => e.DFecHoraReg)
                .HasDefaultValueSql("(getdate())")
                .HasComment("Fecha y hora del servidor del registro.")
                .HasColumnType("datetime")
                .HasColumnName("dFecHoraReg");
            entity.Property(e => e.DFecMod)
                .HasComment("Fecha del sistema de la última modificación.")
                .HasColumnName("dFecMod");
            entity.Property(e => e.DFecReg)
                .HasComment("Fecha del sistema de registro.")
                .HasColumnName("dFecReg");
            entity.Property(e => e.IdAgencia)
                .HasComment("Identificador de la agencia asignada.")
                .HasColumnName("idAgencia");
            entity.Property(e => e.IdUsuAsig)
                .HasComment("Identificador del usuario.")
                .HasColumnName("idUsuAsig");
            entity.Property(e => e.IdUsuMod)
                .HasComment("Identificador del último usuario que realizó una modificación.")
                .HasColumnName("idUsuMod");
            entity.Property(e => e.IdUsuReg)
                .HasComment("Identificador del usuario que registró.")
                .HasColumnName("idUsuReg");
            entity.Property(e => e.LPrincipal)
                .HasComment("Indicador de agencia principal, el valor por defecto que se cargará.")
                .HasColumnName("lPrincipal");
            entity.Property(e => e.LVigente)
                .HasDefaultValue(true)
                .HasComment("Indicador de vigencia del registro")
                .HasColumnName("lVigente");
        });

        modelBuilder.Entity<SiFinAgenciaGeolocalizacion>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("SI_FinAgenciaGeolocalizacion", tb => tb.HasComment("Tabla para registrar Geolocalización de una Agencia."));

            entity.Property(e => e.DFechaRegistro)
                .HasComment("Fecha de Registro.")
                .HasColumnType("datetime")
                .HasColumnName("dFechaRegistro");
            entity.Property(e => e.IdAgencia)
                .HasComment("Identificador de Agencia [SI_FinAgencia].")
                .HasColumnName("idAgencia");
            entity.Property(e => e.IdAgenciaGeolocalizacion)
                .ValueGeneratedOnAdd()
                .HasComment("Identificador de AgenciaGeolocalización.")
                .HasColumnName("idAgenciaGeolocalizacion");
            entity.Property(e => e.IdGeolocalizacion)
                .HasComment("Identificador de Geolocalización [SI_FinGeolocalizacion].")
                .HasColumnName("idGeolocalizacion");
            entity.Property(e => e.IdUsuario)
                .HasComment("Identificador de Usuario Registro [SI_FinUsuario].")
                .HasColumnName("idUsuario");
            entity.Property(e => e.LVigente)
                .HasComment("Indicador de vigencia del registro 1:vigente , 0:No vigente.")
                .HasColumnName("lVigente");
        });

        modelBuilder.Entity<SiFinAgencium>(entity =>
        {
            entity.HasKey(e => e.IdAgencia).HasName("PK__SI_FinAg__2F1742926D2D2E85");

            entity.ToTable("SI_FinAgencia", tb =>
                {
                    tb.HasComment("Agencias / Oficinas de la entidad");
                    tb.HasTrigger("trgAgencia");
                });

            entity.Property(e => e.IdAgencia)
                .HasComment("Código de agencia - SI_FinAgencia")
                .HasColumnName("idAgencia");
            entity.Property(e => e.CCodSbs)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasComment("Código SBS asignado para la agencia")
                .HasColumnName("cCodSBS");
            entity.Property(e => e.CDirección)
                .HasMaxLength(120)
                .IsUnicode(false)
                .HasComment("Dirección de la agencia")
                .HasColumnName("cDirección");
            entity.Property(e => e.CFono)
                .HasMaxLength(120)
                .IsUnicode(false)
                .HasComment("Número de teléfono de la agencia")
                .HasColumnName("cFono");
            entity.Property(e => e.CNomCorto)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Código interno de la agencia")
                .HasColumnName("cNomCorto");
            entity.Property(e => e.CNombreAge)
                .HasMaxLength(120)
                .IsUnicode(false)
                .HasComment("Descripción de la agencia / oficina especial")
                .HasColumnName("cNombreAge");
            entity.Property(e => e.CNroResolucion)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Número de resolución que aprueba la apertura de la agencia")
                .HasColumnName("cNroResolucion");
            entity.Property(e => e.CRefDirec)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasComment("Referencia de la ubicación de la agencia")
                .HasColumnName("cRefDirec");
            entity.Property(e => e.DfechaCreacion)
                .HasComment("Fecha de creación de la agencia")
                .HasColumnType("datetime")
                .HasColumnName("dfechaCreacion");
            entity.Property(e => e.IdCategoria)
                .HasComment("Identificador de la Categoría de Oficina")
                .HasColumnName("idCategoria");
            entity.Property(e => e.IdTipEsquemaCaja)
                .HasComment("Define el esquema de trabajo de la agencia: 1(Ventanilla - Caja pulmón - Bóveda) ó 2(Ventanilla - Bóveda)")
                .HasColumnName("idTipEsquemaCaja");
            entity.Property(e => e.IdTipoOficina)
                .HasComment("Tipo oficina - SI_FinTipoOficina")
                .HasColumnName("idTipoOficina");
            entity.Property(e => e.IdUbigeo)
                .HasComment("Código de Ubigeo - SI_FinUbigeo")
                .HasColumnName("idUbigeo");
            entity.Property(e => e.LAplicaGiros)
                .HasComment("si aplica giros en la oficina")
                .HasColumnName("lAplicaGiros");
            entity.Property(e => e.LEstado)
                .HasComment("Indicador de vigencia del registro 1:vigente , 0:No vigente")
                .HasColumnName("lEstado");
            entity.Property(e => e.NAnioResolucion)
                .HasComment("SI_FinAgencia")
                .HasColumnName("nAnioResolucion");
        });

        modelBuilder.Entity<SiFinPerfil>(entity =>
        {
            entity.HasKey(e => e.IdPerfil).HasName("PK__SI_FinPe__40F13B6006F7ED80");

            entity.ToTable("SI_FinPerfil", tb =>
                {
                    tb.HasComment("Almacena Perfil al que pertenece usuario");
                    tb.HasTrigger("AUD_Del_SI_FinPerfil_TR");
                    tb.HasTrigger("AUD_Ins_SI_FinPerfil_TR");
                    tb.HasTrigger("AUD_Upd_SI_FinPerfil_TR");
                });

            entity.Property(e => e.IdPerfil)
                .HasComment("Identificador de perfil")
                .HasColumnName("idPerfil");
            entity.Property(e => e.CDescripcion)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasComment("Descripción de perfil")
                .HasColumnName("cDescripcion");
            entity.Property(e => e.CPerfil)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Nombre del perfil")
                .HasColumnName("cPerfil");
            entity.Property(e => e.LLimCobertura)
                .HasComment("Identificador de uso de limite de cobertura 1:si, 0: no")
                .HasColumnName("lLimCobertura");
            entity.Property(e => e.LVigente)
                .HasComment("Indicador de vigencia del registro 1:vigente , 0:No vigente")
                .HasColumnName("lVigente");
        });

        modelBuilder.Entity<SiFinPerfilByUsuario>(entity =>
        {
            entity.HasKey(e => e.IdPerfilUsu).HasName("PK__SI_FinPe__FF1B6A7A108157BA");

            entity.ToTable("SI_FinPerfilByUsuario", tb => tb.HasComment("Almacena perfiles asignados a personal"));

            entity.Property(e => e.IdPerfilUsu)
                .HasComment("Identificador de registro")
                .HasColumnName("idPerfilUsu");
            entity.Property(e => e.DFecFin)
                .HasComment("Fecha final del perfil asignado a personal")
                .HasColumnName("dFecFin");
            entity.Property(e => e.DFecIni)
                .HasComment("Fecha de inicio del perfil asignado a personal")
                .HasColumnName("dFecIni");
            entity.Property(e => e.DFechaMod)
                .HasComment("Fecha de modificación del registro")
                .HasColumnType("datetime")
                .HasColumnName("dFechaMod");
            entity.Property(e => e.DFechaReg)
                .HasComment("Fecha de asignación del perfil")
                .HasColumnType("datetime")
                .HasColumnName("dFechaReg");
            entity.Property(e => e.IdPerfil)
                .HasComment("Identificador de perfil")
                .HasColumnName("idPerfil");
            entity.Property(e => e.IdUsuMod)
                .HasComment("Identificador de usuario que realiza modificación")
                .HasColumnName("idUsuMod");
            entity.Property(e => e.IdUsuReg)
                .HasComment("Identificador de usuario que registra el asiento - SI_FinPersonal")
                .HasColumnName("idUsuReg");
            entity.Property(e => e.IdUsuario)
                .HasComment("identificador Usuario - SI_FinPersonal")
                .HasColumnName("idUsuario");
            entity.Property(e => e.LPrincipal)
                .HasComment("Indicador de si el perfil asignado es principal")
                .HasColumnName("lPrincipal");
            entity.Property(e => e.Lvigente)
                .HasComment("Indicador de vigencia del registro 1:vigente , 0:No vigente")
                .HasColumnName("lvigente");

            entity.HasOne(d => d.IdPerfilNavigation).WithMany(p => p.SiFinPerfilByUsuarios)
                .HasForeignKey(d => d.IdPerfil)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SI_FinPerfilByUsuario_idPerfil");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.SiFinPerfilByUsuarios)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SI_FinPerfilByUsuario_idUsuario");
        });

        modelBuilder.Entity<SiFinUsuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PK_SI_WNPersonal");

            entity.ToTable("SI_FinUsuario", tb => tb.HasComment("Guarda a los Usuarios del Sistema "));

            entity.Property(e => e.IdUsuario)
                .HasComment("identificador Usuario - SI_FinPersonal")
                .HasColumnName("idUsuario");
            entity.Property(e => e.CAutogenerado)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Código Autogenerado ")
                .HasColumnName("cAutogenerado");
            entity.Property(e => e.CCtaSalario)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Guarda el Numero de Cuenta donde se le Depositan el Salario ")
                .HasColumnName("cCtaSalario");
            entity.Property(e => e.CEmailInst)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasComment("Email institucional.")
                .HasColumnName("cEmailInst");
            entity.Property(e => e.CNroCuentaCts)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Guarda el Numero de Cuenta donde se Deposita el CTS al Usuario")
                .HasColumnName("cNroCuentaCTS");
            entity.Property(e => e.CRegPensiones)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Descripción del Régimen de Pensiones al que esta Sujeto el Usuario")
                .HasColumnName("cRegPensiones");
            entity.Property(e => e.CTelCelPer)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasComment("Número de teléfono o celular del personal")
                .HasColumnName("cTelCelPer");
            entity.Property(e => e.CWinUser)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Usuario de Acceso al Sistema ")
                .HasColumnName("cWinUser");
            entity.Property(e => e.DFechaMod)
                .HasComment("Fecha de Modificación del Registro del Usuario")
                .HasColumnType("smalldatetime")
                .HasColumnName("dFechaMod");
            entity.Property(e => e.DFechaReg)
                .HasComment("Guarda la Fecha de Registro del Usuario")
                .HasColumnType("smalldatetime")
                .HasColumnName("dFechaReg");
            entity.Property(e => e.DFechaVencAutonomia)
                .HasComment("Fecha de Vigencia de Autonomía")
                .HasColumnName("dFechaVencAutonomia");
            entity.Property(e => e.DInicioPensiones)
                .HasComment("Guarda la Fecha de Inicio de Pensiones ")
                .HasColumnType("datetime")
                .HasColumnName("dInicioPensiones");
            entity.Property(e => e.IdAgencia)
                .HasComment("Código de agencia - SI_FinAgencia")
                .HasColumnName("idAgencia");
            entity.Property(e => e.IdArea)
                .HasComment("Identificador del Área donde Trabaja el Usuario ")
                .HasColumnName("idArea");
            entity.Property(e => e.IdCargo)
                .HasComment("Identificador del Cargo -  SI_FinCargoPersonal")
                .HasColumnName("idCargo");
            entity.Property(e => e.IdCategoria)
                .HasComment("Código de la categoría interna por cada cargo")
                .HasColumnName("idCategoria");
            entity.Property(e => e.IdCli)
                .HasComment("Identificador del Código de Cliente - SI_FinCliente")
                .HasColumnName("idCli");
            entity.Property(e => e.IdEsqComAfp)
                .HasComment("Identificador de la Esq. De Comisión del AFP")
                .HasColumnName("idEsqComAFP");
            entity.Property(e => e.IdEstablecimiento)
                .HasComment("Identificador del Establecimiento  -  SI_FinEstablecimiento")
                .HasColumnName("idEstablecimiento");
            entity.Property(e => e.IdGrupSanguineo)
                .HasComment("Identificador del Grupo Sanguíneo del Usuario ")
                .HasColumnName("idGrupSanguineo");
            entity.Property(e => e.IdInstFinCts)
                .HasComment("Identificador de la Institución donde se Deposita el CTS")
                .HasColumnName("idInstFinCTS");
            entity.Property(e => e.IdInstFinSalario)
                .HasComment("Identificador de la Institución donde se Deposita el Salario")
                .HasColumnName("idInstFinSalario");
            entity.Property(e => e.IdOcupacionPers)
                .HasComment("Identificación de la Ocupación del Personal - SI_FinOcupacion")
                .HasColumnName("idOcupacionPers");
            entity.Property(e => e.IdRegimenPens)
                .HasComment("Identificador del Tipo de Régimen Pensionario -  SI_FinRegimenPensionario")
                .HasColumnName("idRegimenPens");
            entity.Property(e => e.IdRelacionLab)
                .HasComment("Identificador de la Relación Laboral - SI_FINRelacLaboral")
                .HasColumnName("idRelacionLab");
            entity.Property(e => e.IdTipContrato)
                .HasComment("Identificador del Tipo de Contrato del Personal - SI_FinTipContratoPers")
                .HasColumnName("idTipContrato");
            entity.Property(e => e.IdTipoContratoTiempo)
                .HasComment("Identificador del Tipo de Contrato por el Tiempo ")
                .HasColumnName("idTipoContratoTiempo");
            entity.Property(e => e.IdTipoRegimen)
                .HasComment("Identificador del Tipo de Régimen al que Esta Sujeto el Usuario -  SI_FinTipoRegimenPensionario")
                .HasColumnName("idTipoRegimen");
            entity.Property(e => e.IdUsuarioMod)
                .HasComment("identificador Usuario - SI_FinPersonal")
                .HasColumnName("idUsuarioMod");
            entity.Property(e => e.IdUsuarioReg)
                .HasComment("identificador Usuario - SI_FinPersonal")
                .HasColumnName("idUsuarioReg");
            entity.Property(e => e.LChangePass)
                .HasComment("Indicador si Cambio o no Realizo el Cambio de Contraseña")
                .HasColumnName("lChangePass");
            entity.Property(e => e.LDepCtsintsPropia)
                .HasComment("Indicador del Departamento de CTS de la Institución Propia ")
                .HasColumnName("lDepCTSIntsPropia");
            entity.Property(e => e.LDepSalarioIntsPropia)
                .HasComment("Indicador del Salario Institucional Propia")
                .HasColumnName("lDepSalarioIntsPropia");
            entity.Property(e => e.LDiscapacidad)
                .HasComment("Indicador si el Usuario Tiene Alguna Discapacidad ")
                .HasColumnName("lDiscapacidad");
            entity.Property(e => e.LTieneAutonomiaAprobacion)
                .HasComment("Indica usuario tiene autonomía de aprobación: 1:tiene; 0: no tiene ")
                .HasColumnName("lTieneAutonomiaAprobacion");
            entity.Property(e => e.LVigente)
                .HasComment("Indicador de vigencia del registro 1:vigente , 0:No vigente")
                .HasColumnName("lVigente");
        });

        modelBuilder.Entity<SiFinZona>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("SI_FinZona", tb => tb.HasComment("Guarda las Zonas que Agrupan a las Oficinas Especiales o Agencias"));

            entity.Property(e => e.CDesZona)
                .HasMaxLength(120)
                .IsUnicode(false)
                .HasComment("Descripción de la zona")
                .HasColumnName("cDesZona");
            entity.Property(e => e.IdZona)
                .ValueGeneratedOnAdd()
                .HasComment("Identificador de la Zona")
                .HasColumnName("idZona");
            entity.Property(e => e.LVigente)
                .HasComment("Indicador de vigencia del registro 1:vigente , 0:No vigente")
                .HasColumnName("lVigente");
        });

        modelBuilder.Entity<SiFinZonaAgencium>(entity =>
        {
            entity.HasKey(e => e.IdZonaAge);

            entity.ToTable("SI_FinZonaAgencia", tb => tb.HasComment("Registra detalle de deposito CTS"));

            entity.Property(e => e.IdZonaAge)
                .HasComment("identificador de agencia - SI_FinAgencia")
                .HasColumnName("idZonaAge");
            entity.Property(e => e.IdAgencia)
                .HasComment("Código de agencia - SI_FinAgencia")
                .HasColumnName("idAgencia");
            entity.Property(e => e.IdZona)
                .HasComment("Identificador de zona de agencia")
                .HasColumnName("idZona");
            entity.Property(e => e.LVigente)
                .HasComment("Indicador de vigencia del registro 1:vigente , 0:No vigente")
                .HasColumnName("lVigente");
        });
        modelBuilder.HasSequence<int>("DEP_NumCertificado_sec").HasMin(1L);
        modelBuilder.HasSequence<int>("NumeroCpg")
            .HasMin(1L)
            .HasMax(999999L)
            .IsCyclic();
        modelBuilder.HasSequence<int>("NumeroRegVentas")
            .StartsAt(564L)
            .HasMin(1L)
            .HasMax(99999999L);
        modelBuilder.HasSequence("SerieCpg")
            .HasMin(1L)
            .HasMax(999L);
        modelBuilder.HasSequence<int>("SerieRegVentas")
            .HasMin(1L)
            .HasMax(9999L);

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
