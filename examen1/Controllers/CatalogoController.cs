using examen1.Data;
using examen1.Data.Entidades;
using examen1.Filters;
using examen1.Models;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace examen1.Controllers
{
    public class CatalogoController : Controller
    {
        private CatalogoDbContext _context;
        private readonly ILogger<CatalogoController> _logger;

        public CatalogoController(CatalogoDbContext context, ILogger<CatalogoController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IActionResult Index()
        {
            var catalogos = _context.Catalogo
                .Where(w => w.IsSoftDeleted == false)
                .Include(c => c.Genero)
                .Include(c => c.Tipo)
                .ProjectToType<CatalogoVm>()
                .ToList();
            return View(catalogos);
        }

        [ClaimRequirement("Catalogo")]
        [HttpGet]
        public IActionResult Insertar()
        {
            var generos = _context.Genero.Where(w => w.IsSoftDeleted == false).ProjectToType<GeneroVm>().ToList();
            var tipos = _context.Tipo.Where(w => w.IsSoftDeleted == false).ProjectToType<TipoVm>().ToList();

            var itemsGeneros = generos.ConvertAll(g =>
            {
                return new SelectListItem
                {
                    Text = g.Descripcion,
                    Value = g.Id.ToString(),
                    Selected = false
                };
            });

            var itemsTipos = tipos.ConvertAll(t =>
            {
                return new SelectListItem
                {
                    Text = t.Descripcion,
                    Value = t.Id.ToString(),
                    Selected = false
                };
            });

            var catalogo = new CatalogoVm
            {
                Generos = itemsGeneros,
                Tipos = itemsTipos
            };

            return View(catalogo);
        }

        [ClaimRequirement("Catalogo")]
        [HttpPost]
        public IActionResult Insertar(CatalogoVm vm)
        {
            var generos = _context.Genero.Where(w => w.IsSoftDeleted == false).ProjectToType<GeneroVm>().ToList();
            var tipos = _context.Tipo.Where(w => w.IsSoftDeleted == false).ProjectToType<TipoVm>().ToList();

            var itemsGeneros = generos.ConvertAll(g =>
            {
                return new SelectListItem
                {
                    Text = g.Descripcion,
                    Value = g.Id.ToString(),
                    Selected = false
                };
            });

            var itemsTipos = tipos.ConvertAll(t =>
            {
                return new SelectListItem
                {
                    Text = t.Descripcion,
                    Value = t.Id.ToString(),
                    Selected = false
                };
            });

            vm.Generos = itemsGeneros;
            vm.Tipos = itemsTipos;

            if (string.IsNullOrEmpty(vm.Nombre))
            {
                TempData["mensaje"] = "El nombre no puede ir vacío";
                return View(vm);
            }

            if (vm.DuracionHoras <= 0)
            {
                TempData["mensaje"] = "La duración debe ser mayor a 0";
                return View(vm);
            }

            if (vm.FechaLanzamiento > DateTime.Now)
            {
                TempData["mensaje"] = "La fecha de lanzamiento no puede ser futura";
                return View(vm);
            }

            // Obtener usuario de la sesión
            var sesionBase64 = HttpContext.Session.GetString("UsuarioObjeto");
            var base64EncodedBytes = System.Convert.FromBase64String(sesionBase64);
            var sesion = System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
            UsuarioVm UsuarioObjeto = JsonConvert.DeserializeObject<UsuarioVm>(sesion);
            var nuevoCatalogo = Catalogo.Create(vm.Nombre, vm.DuracionHoras, vm.Descripcion, vm.FechaLanzamiento, vm.GeneroId, vm.TipoId);
            nuevoCatalogo.Createby = UsuarioObjeto.UsuarioId;
            nuevoCatalogo.ModifiedBy = UsuarioObjeto.UsuarioId;

            _context.Catalogo.Add(nuevoCatalogo);
            _context.SaveChanges();

            TempData["mensaje"] = "Se insertó el catálogo correctamente";
            return RedirectToAction("Index");
        }

        [ClaimRequirement("Catalogo")]
        [HttpGet]
        public IActionResult Editar(Guid id)
        {
            var catalogo = _context.Catalogo
                .Include(c => c.Genero)
                .Include(c => c.Tipo)
                .FirstOrDefault(c => c.Id == id && !c.IsSoftDeleted);

            if (catalogo == null)
            {
                TempData["mensaje"] = "El catálogo no existe";
                return RedirectToAction("Index");
            }

            var generos = _context.Genero.Where(w => w.IsSoftDeleted == false).ProjectToType<GeneroVm>().ToList();
            var tipos = _context.Tipo.Where(w => w.IsSoftDeleted == false).ProjectToType<TipoVm>().ToList();

            var itemsGeneros = generos.ConvertAll(g =>
            {
                return new SelectListItem
                {
                    Text = g.Descripcion,
                    Value = g.Id.ToString(),
                    Selected = g.Id == catalogo.GeneroId
                };
            });

            var itemsTipos = tipos.ConvertAll(t =>
            {
                return new SelectListItem
                {
                    Text = t.Descripcion,
                    Value = t.Id.ToString(),
                    Selected = t.Id == catalogo.TipoId
                };
            });

            var catalogoVm = new CatalogoVm
            {
                Id = catalogo.Id,
                Nombre = catalogo.Nombre,
                DuracionHoras = catalogo.DuracionHoras,
                Descripcion = catalogo.Descripcion,
                FechaLanzamiento = catalogo.FechaLanzamiento,
                GeneroId = catalogo.GeneroId,
                TipoId = catalogo.TipoId,
                Generos = itemsGeneros,
                Tipos = itemsTipos
            };

            return View(catalogoVm);
        }

        [ClaimRequirement("Catalogo")]
        [HttpPost]
        public IActionResult Editar(CatalogoVm vm)
        {
            var generos = _context.Genero.Where(w => w.IsSoftDeleted == false).ProjectToType<GeneroVm>().ToList();
            var tipos = _context.Tipo.Where(w => w.IsSoftDeleted == false).ProjectToType<TipoVm>().ToList();

            var itemsGeneros = generos.ConvertAll(g =>
            {
                return new SelectListItem
                {
                    Text = g.Descripcion,
                    Value = g.Id.ToString(),
                    Selected = g.Id == vm.GeneroId
                };
            });

            var itemsTipos = tipos.ConvertAll(t =>
            {
                return new SelectListItem
                {
                    Text = t.Descripcion,
                    Value = t.Id.ToString(),
                    Selected = t.Id == vm.TipoId
                };
            });

            vm.Generos = itemsGeneros;
            vm.Tipos = itemsTipos;

            if (string.IsNullOrEmpty(vm.Nombre))
            {
                TempData["mensaje"] = "El nombre no puede ir vacío";
                return View(vm);
            }

            if (vm.DuracionHoras <= 0)
            {
                TempData["mensaje"] = "La duración debe ser mayor a 0";
                return View(vm);
            }

            if (vm.FechaLanzamiento > DateTime.Now)
            {
                TempData["mensaje"] = "La fecha de lanzamiento no puede ser futura";
                return View(vm);
            }

            var catalogoExistente = _context.Catalogo.FirstOrDefault(c => c.Id == vm.Id && !c.IsSoftDeleted);
            if (catalogoExistente == null)
            {
                TempData["mensaje"] = "El catálogo no existe";
                return RedirectToAction("Index");
            }

            // Obtener usuario de la sesión
            var sesionBase64 = HttpContext.Session.GetString("UsuarioObjeto");
            var base64EncodedBytes = System.Convert.FromBase64String(sesionBase64);
            var sesion = System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
            UsuarioVm UsuarioObjeto = JsonConvert.DeserializeObject<UsuarioVm>(sesion);

            // Usar tu método Update actual
            catalogoExistente.Update(vm);

            // Asignar manualmente ModifiedBy
            catalogoExistente.ModifiedBy = UsuarioObjeto.UsuarioId;

            _context.SaveChanges();

            TempData["mensaje"] = "Se editó el catálogo correctamente";
            return RedirectToAction("Index");
        }

        [ClaimRequirement("Catalogo")]
        [HttpGet]
        public IActionResult Eliminar(Guid id)
        {
            var catalogo = _context.Catalogo
                .Where(w => w.IsSoftDeleted == false && w.Id == id)
                .ProjectToType<CatalogoVm>()
                .FirstOrDefault();

            return View(catalogo);
        }

        [ClaimRequirement("Catalogo")]
        [HttpPost]
        public IActionResult Eliminar(CatalogoVm vm)
        {
            var catalogoActual = _context.Catalogo.Where(w => w.IsSoftDeleted == false && w.Id == vm.Id).FirstOrDefault();

            // Obtener usuario de la sesión
            var sesionBase64 = HttpContext.Session.GetString("UsuarioObjeto");
            var base64EncodedBytes = System.Convert.FromBase64String(sesionBase64);
            var sesion = System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
            UsuarioVm UsuarioObjeto = JsonConvert.DeserializeObject<UsuarioVm>(sesion);
            catalogoActual.Delete();
            catalogoActual.ModifiedBy = UsuarioObjeto.UsuarioId;

            _context.SaveChanges();

            TempData["mensaje"] = "Se eliminó el catálogo correctamente";
            return RedirectToAction("Index");
        }

        [ClaimRequirement("Catalogo")]
        [HttpGet]
        public IActionResult Buscar()
        {
            return View(new CatalogoVm());
        }

        [ClaimRequirement("Catalogo")]
        [HttpPost]
        public IActionResult BuscarCatalogo([FromForm] CatalogoVm Vm)
        {
            try
            {
                var catalogos = _context.Catalogo
                    .Where(w => w.IsSoftDeleted == false &&
                           w.Nombre.ToLower().Contains(Vm.Nombre.ToLower()))
                    .Include(p => p.Genero)
                    .Include(p => p.Tipo)
                    .ProjectToType<CatalogoVm>()
                    .ToList();

                if (catalogos.Count <= 0)
                    return new JsonResult(AppResult.Error("No se encontró ningún catálogo con ese nombre"));
                else
                    return new JsonResult(AppResult.Success("Catálogo(s) encontrado(s)", catalogos));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al buscar catálogos");
                return new JsonResult(AppResult.Error("Error al buscar catálogos"));
            }
        }




        [ClaimRequirement("Catalogo")]
        [HttpGet]
        public IActionResult BuscarPorTipo()
        {
            var tipos = _context.Tipo.Where(w => w.IsSoftDeleted == false).ProjectToType<TipoVm>().ToList();
            var itemsTipos = tipos.ConvertAll(t =>
            {
                return new SelectListItem
                {
                    Text = t.Descripcion,
                    Value = t.Id.ToString(),
                    Selected = false
                };
            });

            var catalogo = new CatalogoVm
            {
                Tipos = itemsTipos
            };

            return View(catalogo);
        }

        [ClaimRequirement("Catalogo")]
        [HttpPost]
        public IActionResult BuscarCatalogoPorTipo([FromForm] CatalogoVm Vm)
        {
            try
            {
                var catalogos = _context.Catalogo
                    .Where(w => w.IsSoftDeleted == false && w.TipoId == Vm.TipoId)
                    .Include(p => p.Genero)
                    .Include(p => p.Tipo)
                    .ProjectToType<CatalogoVm>()
                    .ToList();

                if (catalogos.Count <= 0)
                    return new JsonResult(AppResult.Error("No se encontró ningún catálogo para este tipo"));
                else
                    return new JsonResult(AppResult.Success("Catálogo(s) encontrado(s)", catalogos));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al buscar catálogos por tipo");
                return new JsonResult(AppResult.Error("Error al buscar catálogos por tipo"));
            }
        }

        [ClaimRequirement("Catalogo")]
        [HttpGet]
        public IActionResult BuscarPorGenero()
        {
            var generos = _context.Genero.Where(w => w.IsSoftDeleted == false).ProjectToType<GeneroVm>().ToList();
            var itemsGeneros = generos.ConvertAll(g =>
            {
                return new SelectListItem
                {
                    Text = g.Descripcion,
                    Value = g.Id.ToString(),
                    Selected = false
                };
            });

            var catalogo = new CatalogoVm
            {
                Generos = itemsGeneros
            };

            return View(catalogo);
        }

        [ClaimRequirement("Catalogo")]
        [HttpPost]
        public IActionResult BuscarCatalogoPorGenero([FromForm] CatalogoVm Vm)
        {
            try
            {
                var catalogos = _context.Catalogo
                    .Where(w => w.IsSoftDeleted == false && w.GeneroId == Vm.GeneroId)
                    .Include(p => p.Genero)
                    .Include(p => p.Tipo)
                    .ProjectToType<CatalogoVm>()
                    .ToList();

                if (catalogos.Count <= 0)
                    return new JsonResult(AppResult.Error("No se encontró ningún catálogo para este género"));
                else
                    return new JsonResult(AppResult.Success("Catálogo(s) encontrado(s)", catalogos));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al buscar catálogos por género");
                return new JsonResult(AppResult.Error("Error al buscar catálogos por género"));
            }
        }
    }
}