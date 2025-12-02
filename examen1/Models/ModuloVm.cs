namespace examen1.Models
{
    public class ModuloVm
    {
        public Guid ModuloId { get; set; }
        public string Nombre { get; set; }
        public string Metodo { get; set; }
        public string Controller { get; set; }
        public Guid ModuloAgrupadoId { set; get; }
    }
}

