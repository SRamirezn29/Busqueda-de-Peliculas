namespace examen1.Data.Entidades
{
    public class ModulosRoles
    {
        public Guid ModulosRolesId { get; set; }
        public string Descripcion { get; set; }

        public Guid CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public Guid ModifiedBy { get; set; }
        public DateTime ModifiedDate { get; set; }
        public bool IsSoftDeleted { get; set; }
        public Guid ModuloId { get; set; }
        public Modulo Modulo { get; set; }
        public Guid RolId { get; set; }
        public Rol Rol { get; set; }
    }
}
