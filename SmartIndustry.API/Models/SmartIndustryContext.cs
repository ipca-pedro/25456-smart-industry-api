using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace SmartIndustry.API.Models;

public partial class SmartIndustryContext : DbContext
{
    public SmartIndustryContext()
    {
    }

    public SmartIndustryContext(DbContextOptions<SmartIndustryContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AliseEstabilidadeTurno> AliseEstabilidadeTurnos { get; set; }

    public virtual DbSet<AnaliseConfortoHorario> AnaliseConfortoHorarios { get; set; }

    public virtual DbSet<AnaliseEstabilidadeTurno> AnaliseEstabilidadeTurnos { get; set; }

    public virtual DbSet<DadosSensoresLimpo> DadosSensoresLimpos { get; set; }

    public virtual DbSet<Livetelemetry> Livetelemetries { get; set; }

    public virtual DbSet<Machine> Machines { get; set; }

    public virtual DbSet<RelatorioClimaComparativo> RelatorioClimaComparativos { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=iotdb;Username=admin;Password=changeme");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AliseEstabilidadeTurno>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("alise_estabilidade_turnos");

            entity.Property(e => e.InstabilidadeTurno).HasColumnName("Instabilidade_Turno");
            entity.Property(e => e.NivelRiscoInstabilidade)
                .HasColumnType("character varying")
                .HasColumnName("Nivel_Risco_Instabilidade");
            entity.Property(e => e.Polo).HasColumnType("character varying");
            entity.Property(e => e.Responsavel).HasColumnType("character varying");
            entity.Property(e => e.Turno).HasColumnType("character varying");
        });

        modelBuilder.Entity<AnaliseConfortoHorario>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("analise_conforto_horario");

            entity.Property(e => e.DataHora).HasColumnType("timestamp without time zone");
            entity.Property(e => e.IndiceConforto).HasColumnName("Indice_Conforto");
            entity.Property(e => e.MediaHumidade).HasColumnName("media humidade");
            entity.Property(e => e.MediaTemperatura).HasColumnName("media temperatura");
            entity.Property(e => e.NivelConforto)
                .HasColumnType("character varying")
                .HasColumnName("Nivel_Conforto");
            entity.Property(e => e.Polo).HasColumnType("character varying");
        });

        modelBuilder.Entity<AnaliseEstabilidadeTurno>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("analise_estabilidade_turnos");

            entity.Property(e => e.InstabilidadeTurno).HasColumnName("Instabilidade_Turno");
            entity.Property(e => e.NivelRiscoInstabilidade)
                .HasColumnType("character varying")
                .HasColumnName("Nivel_Risco_Instabilidade");
            entity.Property(e => e.Polo).HasColumnType("character varying");
            entity.Property(e => e.Responsavel).HasColumnType("character varying");
            entity.Property(e => e.Turno).HasColumnType("character varying");
        });

        modelBuilder.Entity<DadosSensoresLimpo>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("dados_sensores_limpos");

            entity.Property(e => e.DataHora).HasColumnType("timestamp without time zone");
            entity.Property(e => e.DiaSemana)
                .HasColumnType("character varying")
                .HasColumnName("Dia_Semana");
            entity.Property(e => e.Id)
                .HasColumnType("character varying")
                .HasColumnName("ID");
            entity.Property(e => e.Polo).HasColumnType("character varying");
            entity.Property(e => e.Responsavel).HasColumnType("character varying");
            entity.Property(e => e.Sensor)
                .HasColumnType("character varying")
                .HasColumnName("sensor");
            entity.Property(e => e.Tipo).HasColumnType("character varying");
            entity.Property(e => e.Turno).HasColumnType("character varying");
            entity.Property(e => e.Unidade).HasColumnType("character varying");
            entity.Property(e => e.Validação).HasColumnType("character varying");
        });

        modelBuilder.Entity<Livetelemetry>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("livetelemetry_pkey");

            entity.ToTable("livetelemetry");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Machineid).HasColumnName("machineid");
            entity.Property(e => e.Recordedat)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("recordedat");
            entity.Property(e => e.Value)
                .HasPrecision(10, 2)
                .HasColumnName("value");

            entity.HasOne(d => d.Machine).WithMany(p => p.Livetelemetries)
                .HasForeignKey(d => d.Machineid)
                .HasConstraintName("livetelemetry_machineid_fkey");
        });

        modelBuilder.Entity<Machine>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("machines_pkey");

            entity.ToTable("machines");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Location)
                .HasMaxLength(50)
                .HasColumnName("location");
            entity.Property(e => e.Maxthreshold)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("90.0")
                .HasColumnName("maxthreshold");
            entity.Property(e => e.Minthreshold)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("10.0")
                .HasColumnName("minthreshold");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'Active'::character varying")
                .HasColumnName("status");
            entity.Property(e => e.Type)
                .HasMaxLength(50)
                .HasColumnName("type");
        });

        modelBuilder.Entity<RelatorioClimaComparativo>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("relatorio_clima_comparativo");

            entity.Property(e => e.DataHora).HasColumnType("timestamp without time zone");
            entity.Property(e => e.DifAbsolutaTemp).HasColumnName("dif_absoluta_temp");
            entity.Property(e => e.DifHumAbsoluta).HasColumnName("dif_hum_absoluta");
            entity.Property(e => e.EsforcoClimatizacao).HasColumnName("esforco_climatizacao");
            entity.Property(e => e.HourlyRelativeHumidity2m).HasColumnName("hourly.relative_humidity_2m");
            entity.Property(e => e.HourlyTemperature2m).HasColumnName("hourly.temperature_2m");
            entity.Property(e => e.HumMedia).HasColumnName("Hum_Media");
            entity.Property(e => e.Polo).HasColumnType("character varying");
            entity.Property(e => e.TempMedia).HasColumnName("Temp_Media");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("users_pkey");

            entity.ToTable("users");

            entity.HasIndex(e => e.Username, "users_username_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Createdat)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("createdat");
            entity.Property(e => e.Passwordhash)
                .HasMaxLength(255)
                .HasColumnName("passwordhash");
            entity.Property(e => e.Role)
                .HasMaxLength(20)
                .HasDefaultValueSql("'Operator'::character varying")
                .HasColumnName("role");
            entity.Property(e => e.Username)
                .HasMaxLength(50)
                .HasColumnName("username");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
