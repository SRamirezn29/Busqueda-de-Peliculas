using examen1.Data.Entidades;
using Microsoft.EntityFrameworkCore;
using static examen1.Data.EntityConfig;
using static examen1.Data.EntityConfig.TipoConfig;


namespace examen1.Data
{
    public class CatalogoDbContext : DbContext
    {

        public CatalogoDbContext(DbContextOptions<CatalogoDbContext> options) : base(options) { }
        public DbSet<Catalogo> Catalogo { get; set; }
        public DbSet<Genero> Genero { get; set; }
        public DbSet<Tipo> Tipo { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<ModuloAgrupados> ModuloAgrupados { get; set; }
        public DbSet<Modulo> Modulo { get; set; }
        public DbSet<Rol> Rol { get; set; }
        public DbSet<ModulosRoles> ModulosRoles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new CatalogoConfig());
            modelBuilder.ApplyConfiguration(new GeneroConfig());
            modelBuilder.ApplyConfiguration(new TipoConfig());
            modelBuilder.ApplyConfiguration(new UsuarioConfig());
            modelBuilder.ApplyConfiguration(new ModuloAgrupadosConfig());
            modelBuilder.ApplyConfiguration(new ModuloConfig());
            modelBuilder.ApplyConfiguration(new RolConfig());
            modelBuilder.ApplyConfiguration(new ModulosRolesConfig());
        }

    }
}
