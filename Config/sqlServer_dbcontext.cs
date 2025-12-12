using Inmobilaria_Eva2.Modelos;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic.Logging;
using System.Diagnostics.Contracts;

namespace Inmobilaria_Eva2.Config
{
    public class sqlServer_dbcontext : DbContext
    {
        // TABLAS
        public DbSet<Agente_Model> Agentes { get; set; }
        public DbSet<Login_Model> Logins { get; set; }
        public DbSet<Cliente_Model> Clientes { get; set; }
        public DbSet<Vivienda_Model> Viviendas { get; set; }
        public DbSet<Estado_Vivienda_Model> Estados_Vivienda { get; set; }
        public DbSet<Contrato_Model> Contratos { get; set; }

        // CONFIGURACIÓN DE CONEXIÓN
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=.;Database=Inmobiliaria_DB;uid=sa;Password=12345;TrustServerCertificate=True;");
            }
        }

        // REGLAS DE NEGOCIO
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Relación Login <-> Agente
            modelBuilder.Entity<Login_Model>()
                .HasOne(l => l.Agente_Propietario)
                .WithOne(a => a.Datos_Acceso)
                .HasForeignKey<Login_Model>(l => l.Id_Agente)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            // 2. Prohibir Borrado en Cascada
            foreach (var relationship in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                relationship.DeleteBehavior = DeleteBehavior.Restrict;
            }

            // 3. Semilla de Datos
            modelBuilder.Entity<Estado_Vivienda_Model>().HasData(
                new Estado_Vivienda_Model { Id = 1, Descripcion_Estado = "Disponible" },
                new Estado_Vivienda_Model { Id = 2, Descripcion_Estado = "Reservada" },
                new Estado_Vivienda_Model { Id = 3, Descripcion_Estado = "Vendida" }
            );

            // 4. Filtros Globales
            modelBuilder.Entity<Agente_Model>().HasQueryFilter(x => x.Esta_Activo);
            modelBuilder.Entity<Cliente_Model>().HasQueryFilter(x => x.Esta_Activo);
            modelBuilder.Entity<Vivienda_Model>().HasQueryFilter(x => x.Esta_Activo);
            modelBuilder.Entity<Contrato_Model>().HasQueryFilter(x => x.Esta_Activo);
        }
    }
}
