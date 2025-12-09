using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace BasesDatosNet.Models;

public partial class LfContext : DbContext
{
    public LfContext()
    {
    }

    public LfContext(DbContextOptions<LfContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Aspnetrole> Aspnetroles { get; set; }

    public virtual DbSet<Aspnetroleclaim> Aspnetroleclaims { get; set; }

    public virtual DbSet<Aspnetuser> Aspnetusers { get; set; }

    public virtual DbSet<Aspnetuserclaim> Aspnetuserclaims { get; set; }

    public virtual DbSet<Aspnetuserlogin> Aspnetuserlogins { get; set; }

    public virtual DbSet<Aspnetusertoken> Aspnetusertokens { get; set; }

    public virtual DbSet<Cliente> Clientes { get; set; }

    public virtual DbSet<Director> Directors { get; set; }

    public virtual DbSet<Documento> Documentos { get; set; }

    public virtual DbSet<Efmigrationshistory> Efmigrationshistories { get; set; }

    public virtual DbSet<Pago> Pagos { get; set; }

    public virtual DbSet<Programa> Programas { get; set; }

    public virtual DbSet<Proyecto> Proyectos { get; set; }

    public virtual DbSet<Recurso> Recursos { get; set; }

    public virtual DbSet<Supervisor> Supervisors { get; set; }

    public virtual DbSet<Tarea> Tareas { get; set; }

    public virtual DbSet<Trabajador> Trabajadors { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    public virtual DbSet<Version> Versions { get; set; }

    public virtual DbSet<Zonatrabajo> Zonatrabajos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=localhost;user=root;database=lf", Microsoft.EntityFrameworkCore.ServerVersion.Parse("10.4.32-mariadb"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_general_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Aspnetrole>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("aspnetroles");

            entity.HasIndex(e => e.NormalizedName, "RoleNameIndex").IsUnique();

            entity.Property(e => e.Name).HasMaxLength(256);
            entity.Property(e => e.NormalizedName).HasMaxLength(256);
        });

        modelBuilder.Entity<Aspnetroleclaim>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("aspnetroleclaims");

            entity.HasIndex(e => e.RoleId, "IX_AspNetRoleClaims_RoleId");

            entity.Property(e => e.Id).HasColumnType("int(11)");

            entity.HasOne(d => d.Role).WithMany(p => p.Aspnetroleclaims)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("FK_AspNetRoleClaims_AspNetRoles_RoleId");
        });

        modelBuilder.Entity<Aspnetuser>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("aspnetusers");

            entity.HasIndex(e => e.NormalizedEmail, "EmailIndex");

            entity.HasIndex(e => e.NormalizedUserName, "UserNameIndex").IsUnique();

            entity.Property(e => e.AccessFailedCount).HasColumnType("int(11)");
            entity.Property(e => e.Email).HasMaxLength(256);
            entity.Property(e => e.LockoutEnd).HasMaxLength(6);
            entity.Property(e => e.NormalizedEmail).HasMaxLength(256);
            entity.Property(e => e.NormalizedUserName).HasMaxLength(256);
            entity.Property(e => e.UserName).HasMaxLength(256);

            entity.HasMany(d => d.Roles).WithMany(p => p.Users)
                .UsingEntity<Dictionary<string, object>>(
                    "Aspnetuserrole",
                    r => r.HasOne<Aspnetrole>().WithMany()
                        .HasForeignKey("RoleId")
                        .HasConstraintName("FK_AspNetUserRoles_AspNetRoles_RoleId"),
                    l => l.HasOne<Aspnetuser>().WithMany()
                        .HasForeignKey("UserId")
                        .HasConstraintName("FK_AspNetUserRoles_AspNetUsers_UserId"),
                    j =>
                    {
                        j.HasKey("UserId", "RoleId")
                            .HasName("PRIMARY")
                            .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });
                        j.ToTable("aspnetuserroles");
                        j.HasIndex(new[] { "RoleId" }, "IX_AspNetUserRoles_RoleId");
                    });
        });

        modelBuilder.Entity<Aspnetuserclaim>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("aspnetuserclaims");

            entity.HasIndex(e => e.UserId, "IX_AspNetUserClaims_UserId");

            entity.Property(e => e.Id).HasColumnType("int(11)");

            entity.HasOne(d => d.User).WithMany(p => p.Aspnetuserclaims)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_AspNetUserClaims_AspNetUsers_UserId");
        });

        modelBuilder.Entity<Aspnetuserlogin>(entity =>
        {
            entity.HasKey(e => new { e.LoginProvider, e.ProviderKey })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });

            entity.ToTable("aspnetuserlogins");

            entity.HasIndex(e => e.UserId, "IX_AspNetUserLogins_UserId");

            entity.Property(e => e.LoginProvider).HasMaxLength(128);
            entity.Property(e => e.ProviderKey).HasMaxLength(128);

            entity.HasOne(d => d.User).WithMany(p => p.Aspnetuserlogins)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_AspNetUserLogins_AspNetUsers_UserId");
        });

        modelBuilder.Entity<Aspnetusertoken>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.LoginProvider, e.Name })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0, 0 });

            entity.ToTable("aspnetusertokens");

            entity.Property(e => e.LoginProvider).HasMaxLength(128);
            entity.Property(e => e.Name).HasMaxLength(128);

            entity.HasOne(d => d.User).WithMany(p => p.Aspnetusertokens)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_AspNetUserTokens_AspNetUsers_UserId");
        });

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.IdCliente).HasName("PRIMARY");

            entity.ToTable("cliente");

            entity.Property(e => e.IdCliente)
                .ValueGeneratedNever()
                .HasColumnType("int(11)")
                .HasColumnName("idCliente");
            entity.Property(e => e.Documentos)
                .HasColumnType("int(11)")
                .HasColumnName("documentos");
            entity.Property(e => e.Proyectos)
                .HasColumnType("int(11)")
                .HasColumnName("proyectos");

            entity.HasOne(d => d.IdClienteNavigation).WithOne(p => p.Cliente)
                .HasForeignKey<Cliente>(d => d.IdCliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("cliente_ibfk_1");
        });

        modelBuilder.Entity<Director>(entity =>
        {
            entity.HasKey(e => e.IdDirector).HasName("PRIMARY");

            entity.ToTable("director");

            entity.Property(e => e.IdDirector)
                .ValueGeneratedNever()
                .HasColumnType("int(11)")
                .HasColumnName("idDirector");
            entity.Property(e => e.GestionProgramas)
                .HasColumnType("int(11)")
                .HasColumnName("gestionProgramas");
            entity.Property(e => e.ZonasCargo)
                .HasColumnType("int(11)")
                .HasColumnName("zonasCargo");

            entity.HasOne(d => d.IdDirectorNavigation).WithOne(p => p.Director)
                .HasForeignKey<Director>(d => d.IdDirector)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("director_ibfk_1");
        });

        modelBuilder.Entity<Documento>(entity =>
        {
            entity.HasKey(e => e.IdDocumento).HasName("PRIMARY");

            entity.ToTable("documento");

            entity.HasIndex(e => e.Propietario, "propietario");

            entity.Property(e => e.IdDocumento)
                .HasColumnType("int(11)")
                .HasColumnName("idDocumento");
            entity.Property(e => e.Estado)
                .HasMaxLength(50)
                .HasColumnName("estado");
            entity.Property(e => e.FechaCreacion).HasColumnName("fechaCreacion");
            entity.Property(e => e.NombreDocumento)
                .HasMaxLength(150)
                .HasColumnName("nombreDocumento");
            entity.Property(e => e.NumeroDocumento)
                .HasMaxLength(100)
                .HasColumnName("numeroDocumento");
            entity.Property(e => e.Propietario)
                .HasColumnType("int(11)")
                .HasColumnName("propietario");
            entity.Property(e => e.TipoDocumento)
                .HasMaxLength(50)
                .HasColumnName("tipoDocumento");

            entity.HasOne(d => d.PropietarioNavigation).WithMany(p => p.DocumentosNavigation)
                .HasForeignKey(d => d.Propietario)
                .HasConstraintName("documento_ibfk_1");
        });

        modelBuilder.Entity<Efmigrationshistory>(entity =>
        {
            entity.HasKey(e => e.MigrationId).HasName("PRIMARY");

            entity.ToTable("__efmigrationshistory");

            entity.Property(e => e.MigrationId).HasMaxLength(150);
            entity.Property(e => e.ProductVersion).HasMaxLength(32);
        });

        modelBuilder.Entity<Pago>(entity =>
        {
            entity.HasKey(e => e.IdPago).HasName("PRIMARY");

            entity.ToTable("pago");

            entity.HasIndex(e => e.IdCliente, "idCliente");

            entity.Property(e => e.IdPago)
                .HasColumnType("int(11)")
                .HasColumnName("idPago");
            entity.Property(e => e.FechaPago).HasColumnName("fechaPago");
            entity.Property(e => e.IdCliente)
                .HasColumnType("int(11)")
                .HasColumnName("idCliente");
            entity.Property(e => e.NombreCliente)
                .HasMaxLength(150)
                .HasColumnName("nombreCliente");

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.Pagos)
                .HasForeignKey(d => d.IdCliente)
                .HasConstraintName("pago_ibfk_1");
        });

        modelBuilder.Entity<Programa>(entity =>
        {
            entity.HasKey(e => e.IdPrograma).HasName("PRIMARY");

            entity.ToTable("programa");

            entity.HasIndex(e => e.ProyectoAsociado, "proyectoAsociado");

            entity.Property(e => e.IdPrograma)
                .HasColumnType("int(11)")
                .HasColumnName("idPrograma");
            entity.Property(e => e.DescripcionPrograma)
                .HasColumnType("text")
                .HasColumnName("descripcionPrograma");
            entity.Property(e => e.FechaImplementacion).HasColumnName("fechaImplementacion");
            entity.Property(e => e.NombrePrograma)
                .HasMaxLength(150)
                .HasColumnName("nombrePrograma");
            entity.Property(e => e.PrioridadPrograma)
                .HasMaxLength(50)
                .HasColumnName("prioridadPrograma");
            entity.Property(e => e.ProyectoAsociado)
                .HasColumnType("int(11)")
                .HasColumnName("proyectoAsociado");

            entity.HasOne(d => d.ProyectoAsociadoNavigation).WithMany(p => p.ProgramasNavigation)
                .HasForeignKey(d => d.ProyectoAsociado)
                .HasConstraintName("programa_ibfk_1");
        });

        modelBuilder.Entity<Proyecto>(entity =>
        {
            entity.HasKey(e => e.IdProyecto).HasName("PRIMARY");

            entity.ToTable("proyecto");

            entity.HasIndex(e => e.Version, "version");

            entity.Property(e => e.IdProyecto)
                .HasColumnType("int(11)")
                .HasColumnName("idProyecto");
            entity.Property(e => e.EstadoProyecto)
                .HasMaxLength(50)
                .HasColumnName("estadoProyecto");
            entity.Property(e => e.FechaFin).HasColumnName("fechaFin");
            entity.Property(e => e.FechaInicio).HasColumnName("fechaInicio");
            entity.Property(e => e.NombreProyecto)
                .HasMaxLength(150)
                .HasColumnName("nombreProyecto");
            entity.Property(e => e.Prioridad)
                .HasMaxLength(30)
                .HasColumnName("prioridad");
            entity.Property(e => e.Programas)
                .HasColumnType("int(11)")
                .HasColumnName("programas");
            entity.Property(e => e.Recursos)
                .HasColumnType("int(11)")
                .HasColumnName("recursos");
            entity.Property(e => e.Tareas)
                .HasColumnType("int(11)")
                .HasColumnName("tareas");
            entity.Property(e => e.Version)
                .HasColumnType("int(11)")
                .HasColumnName("version");

            entity.HasOne(d => d.VersionNavigation).WithMany(p => p.Proyectos)
                .HasForeignKey(d => d.Version)
                .HasConstraintName("proyecto_ibfk_1");
        });

        modelBuilder.Entity<Recurso>(entity =>
        {
            entity.HasKey(e => e.IdRecurso).HasName("PRIMARY");

            entity.ToTable("recurso");

            entity.Property(e => e.IdRecurso)
                .HasColumnType("int(11)")
                .HasColumnName("idRecurso");
            entity.Property(e => e.CantidadRecurso)
                .HasColumnType("int(11)")
                .HasColumnName("cantidadRecurso");
            entity.Property(e => e.EstadoRecurso)
                .HasMaxLength(50)
                .HasColumnName("estadoRecurso");
            entity.Property(e => e.NombreRecurso)
                .HasMaxLength(150)
                .HasColumnName("nombreRecurso");
            entity.Property(e => e.TipoRecurso)
                .HasMaxLength(50)
                .HasColumnName("tipoRecurso");
        });

        modelBuilder.Entity<Supervisor>(entity =>
        {
            entity.HasKey(e => e.IdSupervisor).HasName("PRIMARY");

            entity.ToTable("supervisor");

            entity.Property(e => e.IdSupervisor)
                .ValueGeneratedNever()
                .HasColumnType("int(11)")
                .HasColumnName("idSupervisor");
            entity.Property(e => e.Autorizaciones)
                .HasColumnType("int(11)")
                .HasColumnName("autorizaciones");
            entity.Property(e => e.SupervisionProyectos)
                .HasColumnType("int(11)")
                .HasColumnName("supervisionProyectos");

            entity.HasOne(d => d.IdSupervisorNavigation).WithOne(p => p.Supervisor)
                .HasForeignKey<Supervisor>(d => d.IdSupervisor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("supervisor_ibfk_1");
        });

        modelBuilder.Entity<Tarea>(entity =>
        {
            entity.HasKey(e => e.IdTarea).HasName("PRIMARY");

            entity.ToTable("tarea");

            entity.HasIndex(e => e.Proyecto, "proyecto");

            entity.HasIndex(e => e.RecursoTarea, "recursoTarea");

            entity.Property(e => e.IdTarea)
                .HasColumnType("int(11)")
                .HasColumnName("idTarea");
            entity.Property(e => e.DescripcionTarea)
                .HasColumnType("text")
                .HasColumnName("descripcionTarea");
            entity.Property(e => e.Estado)
                .HasMaxLength(50)
                .HasColumnName("estado");
            entity.Property(e => e.EvidenciaTarea)
                .HasColumnType("text")
                .HasColumnName("evidenciaTarea");
            entity.Property(e => e.FechaAsignacion).HasColumnName("fechaAsignacion");
            entity.Property(e => e.FechaEntrega).HasColumnName("fechaEntrega");
            entity.Property(e => e.Proyecto)
                .HasColumnType("int(11)")
                .HasColumnName("proyecto");
            entity.Property(e => e.RecursoTarea)
                .HasColumnType("int(11)")
                .HasColumnName("recursoTarea");

            entity.HasOne(d => d.ProyectoNavigation).WithMany(p => p.TareasNavigation)
                .HasForeignKey(d => d.Proyecto)
                .HasConstraintName("tarea_ibfk_2");

            entity.HasOne(d => d.RecursoTareaNavigation).WithMany(p => p.Tareas)
                .HasForeignKey(d => d.RecursoTarea)
                .HasConstraintName("tarea_ibfk_1");
        });

        modelBuilder.Entity<Trabajador>(entity =>
        {
            entity.HasKey(e => e.IdTrabajador).HasName("PRIMARY");

            entity.ToTable("trabajador");

            entity.Property(e => e.IdTrabajador)
                .ValueGeneratedNever()
                .HasColumnType("int(11)")
                .HasColumnName("idTrabajador");
            entity.Property(e => e.Especialidad)
                .HasMaxLength(100)
                .HasColumnName("especialidad");
            entity.Property(e => e.RecursosAsignados)
                .HasColumnType("int(11)")
                .HasColumnName("recursosAsignados");
            entity.Property(e => e.TareasAsignadas)
                .HasColumnType("int(11)")
                .HasColumnName("tareasAsignadas");

            entity.HasOne(d => d.IdTrabajadorNavigation).WithOne(p => p.Trabajador)
                .HasForeignKey<Trabajador>(d => d.IdTrabajador)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("trabajador_ibfk_1");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PRIMARY");

            entity.ToTable("usuario");

            entity.Property(e => e.IdUsuario)
                .HasColumnType("int(11)")
                .HasColumnName("idUsuario");
            entity.Property(e => e.Contrasena)
                .HasMaxLength(200)
                .HasColumnName("contrasena");
            entity.Property(e => e.Correo)
                .HasMaxLength(150)
                .HasColumnName("correo");
            entity.Property(e => e.DocumentoIdentidad)
                .HasMaxLength(50)
                .HasColumnName("documentoIdentidad");
            entity.Property(e => e.Estado)
                .HasMaxLength(30)
                .HasColumnName("estado");
            entity.Property(e => e.FechaRegistro).HasColumnName("fechaRegistro");
            entity.Property(e => e.NombreCompleto)
                .HasMaxLength(150)
                .HasColumnName("nombreCompleto");
            entity.Property(e => e.Rol).HasMaxLength(100);
            entity.Property(e => e.TipoDocumento)
                .HasMaxLength(50)
                .HasColumnName("tipoDocumento");
        });

        modelBuilder.Entity<Version>(entity =>
        {
            entity.HasKey(e => e.IdVersion).HasName("PRIMARY");

            entity.ToTable("version");

            entity.Property(e => e.IdVersion)
                .HasColumnType("int(11)")
                .HasColumnName("idVersion");
            entity.Property(e => e.DescripcionVersion)
                .HasColumnType("text")
                .HasColumnName("descripcionVersion");
            entity.Property(e => e.EstadoVersion)
                .HasMaxLength(50)
                .HasColumnName("estadoVersion");
            entity.Property(e => e.FechaCreacion).HasColumnName("fechaCreacion");
        });

        modelBuilder.Entity<Zonatrabajo>(entity =>
        {
            entity.HasKey(e => e.IdZona).HasName("PRIMARY");

            entity.ToTable("zonatrabajo");

            entity.HasIndex(e => e.TrabajadoresZona, "trabajadoresZona");

            entity.Property(e => e.IdZona)
                .HasColumnType("int(11)")
                .HasColumnName("idZona");
            entity.Property(e => e.NombreZona)
                .HasMaxLength(100)
                .HasColumnName("nombreZona");
            entity.Property(e => e.TrabajadoresZona)
                .HasColumnType("int(11)")
                .HasColumnName("trabajadoresZona");

            entity.HasOne(d => d.TrabajadoresZonaNavigation).WithMany(p => p.Zonatrabajos)
                .HasForeignKey(d => d.TrabajadoresZona)
                .HasConstraintName("zonatrabajo_ibfk_1");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
