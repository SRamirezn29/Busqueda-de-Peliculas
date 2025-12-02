namespace examen1.Data.Entidades
{
    public class Modulo
    {
        public Guid ModuloId { get; set; }
        public string Nombre { get; set; }
        public string Controller { get; set; }
        public string Metodo { get; set; }
        public Guid CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public Guid ModifiedBy { get; set; }
        public DateTime ModifiedDate { get; set; }
        public bool IsSoftDeleted { get; set; }
        public Guid ModuloAgrupadoId { set; get; }
        public ModuloAgrupados ModuloAgrupados { get; set; }
        public ICollection<ModulosRoles> ModulosRoles { get; set; }
        public Modulo()
        {
            ModulosRoles = new HashSet<ModulosRoles>();
        }
    }
}

