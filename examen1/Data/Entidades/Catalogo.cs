using examen1.Models;

namespace examen1.Data.Entidades
{
    public class Catalogo
    {
        public Guid Id { get; set; }
        public string Nombre { get; set; }
        public decimal DuracionHoras { get; set; }
        public Guid GeneroId { get; set; }
        public Genero Genero { get; set; }
        public Guid TipoId { get; set; }
        public Tipo Tipo { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaLanzamiento { get; set; }


        public Guid Createby { get; set; }
        public DateTime CreateDate { get; set; }
        public Guid ModifiedBy { get; set; }
        public DateTime ModifiedDate { get; set; }
        public bool IsSoftDeleted { get; set; }


        // Método estático Create similar a Persona.Create
        public static Catalogo Create(string nombre, decimal duracionHoras, string descripcion, DateTime fechaLanzamiento, Guid generoId, Guid tipoId)
        {
            return new Catalogo
            {
                Id = Guid.NewGuid(),
                Nombre = nombre,
                DuracionHoras = duracionHoras,
                Descripcion = descripcion,
                FechaLanzamiento = fechaLanzamiento,
                GeneroId = generoId,
                TipoId = tipoId,
                CreateDate = DateTime.Now,
                IsSoftDeleted = false
            };
        }

        // Método Update similar a Persona.Update
        public void Update(CatalogoVm vm)
        {
            this.Nombre = vm.Nombre;
            this.DuracionHoras = vm.DuracionHoras;
            this.Descripcion = vm.Descripcion;
            this.FechaLanzamiento = vm.FechaLanzamiento;
            this.GeneroId = vm.GeneroId;
            this.TipoId = vm.TipoId;
            this.ModifiedDate = DateTime.Now;
        }

        // Método Delete similar a Persona.Delete
        public void Delete()
        {
            this.IsSoftDeleted = true;
            this.ModifiedDate = DateTime.Now;
        }
    }
}

