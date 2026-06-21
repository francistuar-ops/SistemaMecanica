using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;

namespace SistemaMecanica
{
    // Contexto principal de la base de datos
    public partial class mecanicaEntities : DbContext
    {
        public mecanicaEntities()
            : base("name=mecanicaEntities")
        {
        }

        // Tablas en la base de datos
        public virtual DbSet<Clientes> Clientes { get; set; }
        public virtual DbSet<Vehiculos> Vehiculos { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Configuración de relaciones
            modelBuilder.Entity<Clientes>()
                .HasMany(c => c.Vehiculos)
                .WithRequired(v => v.Clientes)
                .HasForeignKey(v => v.IdCliente)
                .WillCascadeOnDelete(false);
        }
    }

    // Entidad: Tabla Clientes
    [Table("Clientes")]
    public partial class Clientes
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdCliente { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; }

        [StringLength(20)]
        public string Telefono { get; set; }

        [StringLength(150)]
        public string Direccion { get; set; }

        // Relación: Un cliente tiene muchos vehículos
        public virtual ICollection<Vehiculos> Vehiculos { get; set; } = new HashSet<Vehiculos>();
    }

    // Entidad: Tabla Vehiculos
    [Table("Vehiculos")]
    public partial class Vehiculos
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdVehiculo { get; set; }

        [Required]
        [StringLength(10)]
        public string Placa { get; set; }

        [StringLength(50)]
        public string Marca { get; set; }

        [StringLength(50)]
        public string Modelo { get; set; }

        // Clave foránea hacia Clientes
        public int IdCliente { get; set; }

        // Relación: Un vehículo pertenece a un cliente
        public virtual Clientes Clientes { get; set; }
    }
}