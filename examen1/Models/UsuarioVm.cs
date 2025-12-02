using examen1.Models;

namespace examen1.Models
{
    public class UsuarioVm
    {
        public Guid UsuarioId { get; set; }

        public string Nombre { set; get; }

        public string Email { set; get; }

        public string Password { set; get; }


        public RolVm Rol { set; get; }
        public List<ModuloAgrupadosVm> Menu { get; set; }
    }
}


