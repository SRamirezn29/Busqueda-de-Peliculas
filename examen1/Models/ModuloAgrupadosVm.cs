using examen1.Data.Entidades;

namespace examen1.Models
{
    public class ModuloAgrupadosVm
    {
        public Guid ModuloAgrupadosId { get; set; }
        public string Descripcion { get; set; }
        public List<ModuloVm> Modulos { get; set; }
    }
}
