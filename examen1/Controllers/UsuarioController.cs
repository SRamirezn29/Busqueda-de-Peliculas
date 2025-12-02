using examen1.Data;
using examen1.Models;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Security.Cryptography;
using System.Text;

namespace examen1.Controllers
{
    public class UsuarioController : Controller
    {
        private CatalogoDbContext _context;  
        private readonly ILogger<UsuarioController> _logger;
        public UsuarioController(CatalogoDbContext context, ILogger<UsuarioController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IActionResult Index(string Codigo) 
        {
            if (!string.IsNullOrWhiteSpace(Codigo) && Codigo == "1")
            {
                ViewBag.Error = "Su sesion ha experidado";
                ViewBag.ClaseMensaje = "alert alert-warning alert-dismissable";
            }
            HttpContext.Session.Clear();
            return View();
        }

        [HttpPost]
        public IActionResult Index(UsuarioVm vm)
        {
            var user = _context.Usuarios.Where(w => w.Email == vm.Email && w.IsSoftDeleted == false).ProjectToType<UsuarioVm>().FirstOrDefault();
            if (user == null)
            {
                ViewBag.Error = "Usuario o contraseña incorrecto";
                return View(new UsuarioVm());
            }
            vm.Password = GetMD5(vm.Password);
            if (user.Password != vm.Password)
            {
                ViewBag.Error = "Usuario o contraseña incorrecto";
                return View(new UsuarioVm());
            }
            var modulosroles = _context.ModulosRoles.Where(w => w.IsSoftDeleted == false && w.RolId == user.Rol.RolId).ProjectToType<ModulosRolesVm>().ToList();
            var agrupadosid = modulosroles.Select(s => s.Modulo.ModuloAgrupadoId).Distinct().ToList();
            var agrupados = _context.ModuloAgrupados.Where(w => agrupadosid.Contains(w.ModuloAgrupadosId)).ProjectToType<ModuloAgrupadosVm>().ToList();
            foreach (var item in agrupados)
            {
                var modulosactuales = modulosroles.Where(w => w.Modulo.ModuloAgrupadoId == item.ModuloAgrupadosId).Select(s => s.Modulo.ModuloAgrupadoId).Distinct().ToList();
                item.Modulos = item.Modulos.Where(w => modulosactuales.Contains(w.ModuloAgrupadoId)).ToList();
            }
            user.Menu = agrupados;
            user.Password = string.Empty;
            var sesionjson = JsonConvert.SerializeObject(user);
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(sesionjson);
            var sesionbas64 = System.Convert.ToBase64String(plainTextBytes);
            HttpContext.Session.SetString("UsuarioObjeto", sesionbas64);
            return RedirectToAction("Index", "Home");
        }
        private string GetMD5(string str)
        {
            MD5 md5 = MD5CryptoServiceProvider.Create();
            ASCIIEncoding encoding = new ASCIIEncoding();
            byte[] stream = null;
            StringBuilder sb = new StringBuilder();
            stream = md5.ComputeHash(encoding.GetBytes(str));
            for (int i = 0; i < stream.Length; i++) sb.AppendFormat("{0:x2}", stream[i]);
            return sb.ToString();
        }
    }
}
