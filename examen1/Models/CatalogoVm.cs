using Microsoft.AspNetCore.Mvc.Rendering;

namespace examen1.Models
{
    public class CatalogoVm
    {
        public Guid Id { get; set; }
        public string Nombre { get; set; }
        public decimal DuracionHoras { get; set; }
        public Guid GeneroId { get; set; }
        public GeneroVm Genero { get; set; }
        public Guid TipoId { get; set; }
        public TipoVm Tipo { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaLanzamiento { get; set; }

        public List<SelectListItem> Generos { get; set; }
        public List<SelectListItem> Tipos { get; set; }
    }
}
