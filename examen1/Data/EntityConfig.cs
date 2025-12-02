using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using examen1.Data.Entidades;

namespace examen1.Data
{
    public class EntityConfig
    {
        public class CatalogoConfig : IEntityTypeConfiguration<Catalogo>
        {
            public void Configure(EntityTypeBuilder<Catalogo> builder)
            {
                builder.HasKey(x => x.Id);
                builder.Property(s => s.Nombre).HasColumnType("varchar(80)").HasColumnName("Nombre");
                builder.Property(s => s.DuracionHoras).HasColumnType("decimal(5,2)").HasColumnName("Duracion");
                builder.Property(s => s.Descripcion).HasColumnType("varchar(255)").HasColumnName("Descripcion");
                builder.Property(s => s.FechaLanzamiento).HasColumnType("datetime2").HasColumnName("FechaEstreno");
                builder.Property(s => s.CreateDate).HasDefaultValue(DateTime.Now);
            }
        }

        public class GeneroConfig : IEntityTypeConfiguration<Genero>
        {
            public void Configure(EntityTypeBuilder<Genero> builder)
            {
                builder.HasKey(x => x.Id);
                builder.Property(s => s.Descripcion).HasColumnType("varchar(80)").HasColumnName("Descripcion");
                builder.HasMany(s => s.Catalogos).WithOne(s => s.Genero).HasForeignKey(s => s.GeneroId);
                builder.Property(s => s.CreateDate).HasDefaultValue(DateTime.Now);
            }
        }

        public class TipoConfig : IEntityTypeConfiguration<Tipo>
        {
            public void Configure(EntityTypeBuilder<Tipo> builder)
            {
                builder.HasKey(x => x.Id);
                builder.Property(s => s.Descripcion).HasColumnType("varchar(80)").HasColumnName("Descripcion");
                builder.HasMany(s=> s.Catalogos).WithOne(s=> s.Tipo).HasForeignKey(s=> s.TipoId);
                builder.Property(s => s.CreateDate).HasDefaultValue(DateTime.Now);
            }

            public class ModuloAgrupadosConfig : IEntityTypeConfiguration<ModuloAgrupados>
            {
                public void Configure(EntityTypeBuilder<ModuloAgrupados> builder)
                {
                    builder.HasKey(x => x.ModuloAgrupadosId);
                    builder.HasMany(x => x.Modulos).WithOne(a => a.ModuloAgrupados).HasForeignKey(x => x.ModuloAgrupadoId);
                }
            }
            public class ModuloConfig : IEntityTypeConfiguration<Modulo>
            {
                public void Configure(EntityTypeBuilder<Modulo> builder)
                {
                    builder.HasKey(x => x.ModuloId);
                    builder.HasMany(x => x.ModulosRoles).WithOne(a => a.Modulo).HasForeignKey(x => x.ModuloId);
                }
            }
            public class RolConfig : IEntityTypeConfiguration<Rol>
            {
                public void Configure(EntityTypeBuilder<Rol> builder)
                {
                    builder.HasKey(x => x.RolId);
                    builder.HasMany(x => x.ModulosRoles).WithOne(a => a.Rol).HasForeignKey(x => x.RolId);
                    builder.HasMany(x => x.Usuarios).WithOne(a => a.Rol).HasForeignKey(x => x.RolId);
                }
            }
            public class UsuarioConfig : IEntityTypeConfiguration<Usuario>
            {
                public void Configure(EntityTypeBuilder<Usuario> builder)
                {
                    builder.HasKey(x => x.UsuarioId);

                }
            }
            public class ModulosRolesConfig : IEntityTypeConfiguration<ModulosRoles>
            {
                public void Configure(EntityTypeBuilder<ModulosRoles> builder)
                {
                    builder.HasKey(x => x.ModulosRolesId);

                }
            }
        }
    }
}
