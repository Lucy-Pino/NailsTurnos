using Microsoft.EntityFrameworkCore;
using NailsTurnos.BD.Datos.Entity;

namespace NailsTurnos.BD.Datos
{
    public class AppDbContext : DbContext
    {
        public DbSet<Cliente> Clientes { get; set; } //tabla Clientes
        public DbSet<Pago> Pagos { get; set; } //tabla Pagos
        public DbSet<Servicio> Servicios { get; set; } //tabla Servicios
        public DbSet<Turno> Turnos { get; set; } //tabla Turnos


        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        protected AppDbContext()
        {
        }
    }
}
