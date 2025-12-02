namespace examen1.Data.Entidades
{
    public class ModuloAgrupados
    {
        public Guid ModuloAgrupadosId { get; set; }
        public string Descripcion { get; set; }

        public Guid CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public Guid ModifiedBy { get; set; }
        public DateTime ModifiedDate { get; set; }
        public bool IsSoftDeleted { get; set; }
        public ICollection<Modulo> Modulos { get; set; }
        public ModuloAgrupados()
        {
            Modulos = new HashSet<Modulo>();
        }
    }
}
