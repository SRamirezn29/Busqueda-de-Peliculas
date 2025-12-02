namespace examen1.Data.Entidades
{
    public class Genero
    {
        public Guid Id { get; set; }
        public string Descripcion { get; set; }
        public ICollection<Catalogo> Catalogos { get; set; }

        public Guid Createby { get; set; }
        public DateTime CreateDate { get; set; }
        public Guid ModifiedBy { get; set; }
        public DateTime ModifiedDate { get; set; }
        public bool IsSoftDeleted { get; set; }

        public void Delete()
        {
            this.IsSoftDeleted = true;
            this.ModifiedDate = DateTime.Now;
        }
    }

}
