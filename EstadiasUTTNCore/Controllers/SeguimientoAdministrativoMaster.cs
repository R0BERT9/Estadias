using DocumentFormat.OpenXml.Bibliography;
using EstadiasUTTNCore.Models;
using EstadiasUTTNCore.ViewModel;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace EstadiasUTTNCore.Controllers
{
    // [CustomAuthorize(Users = "1")]
    public class SeguimientoAdministrativoMasterController : Controller
    {
        private readonly DBConnection db;
        private readonly IWebHostEnvironment _env; 
        private readonly MongoDBConnection _mongo;

        // Propiedades para simplificar el acceso a catálogos (Respetando lógica original)
        private List<Grupo> grupos => db.GetGrupos();
        private List<Carrera> carreras => db.GetCarrera();
        private List<Area> areas => db.GetAreas();
        private List<Turno> turnos => db.GetTurnos();
        private List<Grado> grados => db.GetGrados();

        // Inyectamos DB y Ambiente para rutas físicas
        public SeguimientoAdministrativoMasterController(DBConnection _db, IWebHostEnvironment env, MongoDBConnection mongo)
        {
            db = _db;
            _env = env; // Asignamos a _env
            _mongo = mongo;
        }

        // GET: SeguimientoAdministrativoMaster
        public IActionResult Index()
        {
            var LSegAdmin = db.GetSeguimientoAdministrativos(0);
            ViewBag.Grupos = grupos;
            ViewBag.Carreras = carreras;
            ViewBag.Areas = areas;
            ViewBag.Turnos = turnos;
            ViewBag.Grados = grados;
            ViewBag.UsuarioArea = 0;

            return View(LSegAdmin);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult FiltrarSeguimientoMaster(int? idCarrera = null, int? idArea = null, int? idTurno = null, int? idGrado = null, int? idGrupo = null, string busqueda = "")
        {
            List<SeguimientoAdministrativo> segAdminFiltrados;
            try
            {
                var selCarrera = idCarrera;
                var selArea = idArea;
                var selTurno = idTurno;
                var selGrado = idGrado;
                var selGrupo = idGrupo;

                idCarrera = (idCarrera > 0) ? idCarrera : null;
                idArea = (idArea > 0) ? idArea : null;
                idTurno = (idTurno > 0) ? idTurno : null;
                idGrado = (idGrado > 0) ? idGrado : null;
                idGrupo = (idGrupo > 0) ? idGrupo : null;

                var vinc = db.GetVincSegAdmins(1, null, null, null, null, null);
                IEnumerable<VincSegAdmin> q = vinc;
                if (idCarrera.HasValue) q = q.Where(v => v.IdCarrera == idCarrera.Value);
                if (idArea.HasValue) q = q.Where(v => v.IdArea == idArea.Value);
                if (idTurno.HasValue) q = q.Where(v => v.IdTurno == idTurno.Value);
                if (idGrado.HasValue) q = q.Where(v => v.IdGrado == idGrado.Value);
                if (idGrupo.HasValue) q = q.Where(v => v.IdGrupo == idGrupo.Value);

                var userSet = new HashSet<string>(q.Select(v => v.Username), StringComparer.OrdinalIgnoreCase);
                var LSegAdmin = db.GetSeguimientoAdministrativos(0);

                segAdminFiltrados = LSegAdmin
                    .Where(s => userSet.Contains(s.Username))
                    .Where(s => string.IsNullOrWhiteSpace(busqueda) ||
                                s.Username.Contains(busqueda, StringComparison.OrdinalIgnoreCase) ||
                                s.NombreAlumno.Contains(busqueda, StringComparison.OrdinalIgnoreCase) ||
                                s.Paterno.Contains(busqueda, StringComparison.OrdinalIgnoreCase) ||
                                s.Materno.Contains(busqueda, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                ViewBag.Grupos = grupos;
                ViewBag.Carreras = carreras;
                ViewBag.Areas = areas;
                ViewBag.Turnos = turnos;
                ViewBag.Grados = grados;
                ViewBag.UsuarioArea = 0;
                ViewBag.SelectedCarrera = selCarrera;
                ViewBag.SelectedArea = selArea;
                ViewBag.SelectedTurno = selTurno;
                ViewBag.SelectedGrado = selGrado;
                ViewBag.SelectedGrupo = selGrupo;
                ViewBag.SearchText = busqueda;

                return View("Index", segAdminFiltrados);
            }
            catch (Exception)
            {
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public IActionResult Index(int IdSeguimientoAdministrativo, string matricula, string campo)
        {
            int res = db.SetSeguimientoAdministrativo(IdSeguimientoAdministrativo, matricula, campo, 1);
            var LSegAdmin = db.GetSeguimientoAdministrativos(0);
            return View(LSegAdmin);
        }

        [HttpPost]
        public string AddDocumentStatus(int IdSeguimientoAdministrativo, string matricula, string campo)
        {
            int res = db.SetSeguimientoAdministrativo(IdSeguimientoAdministrativo, matricula, campo, 1);
            var segAdmin = (res > 0) ? db.GetSeguimientoAdministrativos(0).FirstOrDefault(x => x.Matricula == matricula) : new SeguimientoAdministrativo();
            return JsonSerializer.Serialize(segAdmin);
        }

        [HttpPost]
        public string RemoveDocumentStatus(int IdSeguimientoAdministrativo, string matricula, string campo)
        {
            int res = db.SetSeguimientoAdministrativo(IdSeguimientoAdministrativo, matricula, campo, 2);
            var segAdmin = (res > 0) ? db.GetSeguimientoAdministrativos(0).FirstOrDefault(x => x.Matricula == matricula) : new SeguimientoAdministrativo();
            return JsonSerializer.Serialize(segAdmin);
        }

        public IActionResult VerDocumento(string matricula, string tipo)
        {
            var LSegAdmin = db.GetSeguimientoAdministrativos(0);
            var segAdmin = LSegAdmin.FirstOrDefault(x => x.Matricula == matricula);
            if (segAdmin == null) return NotFound();

            string nombreArchivo = GetNombreArchivo(segAdmin, tipo);
            if (string.IsNullOrEmpty(nombreArchivo)) return NotFound();

            string gen = segAdmin.Año?.Replace(" ", "_") ?? "SinGeneracion";
            string car = segAdmin.Nombre?.Replace(" ", "_") ?? "SinCarrera";
            string gra = segAdmin.Grado?.Replace(" ", "_") ?? "SinGrado";

            string rutaRelativa = Path.Combine("Media", "DocumentosAlumnos", gen, car, gra, segAdmin.Matricula, nombreArchivo);
            string rutaFisica = Path.Combine(_env.WebRootPath, rutaRelativa);

            if (!System.IO.File.Exists(rutaFisica)) return NotFound();
            return PhysicalFile(rutaFisica, "application/pdf");
        }

        [HttpGet]
        public JsonResult GetEspecialidadesByCarrera(int? idCarrera)
        {
            var vinc = db.GetVincSegAdmins(1, idCarrera, null, null, null, null);
            var ids = vinc.Where(v => v.IdCarrera == idCarrera).Select(v => v.IdArea).Distinct().ToList();
            var result = areas.Where(a => ids.Contains(a.IdArea)).Select(e => new { Value = e.IdArea, Text = e.nombre }).OrderBy(e => e.Text).ToList();
            return Json(result);
        }

        [HttpGet]
        public JsonResult GetGruposByCarreraAndEspecialidad(int? idCarrera, int? idEspecialidad, int? idGrado = null, int? idTurno = null)
        {
            var vinc = db.GetVincSegAdmins(1, idCarrera, idEspecialidad, idTurno, idGrado, null);
            var ids = vinc.Select(v => v.IdGrupo).Distinct().ToList();
            var result = grupos.Where(g => ids.Contains(g.IdGrupo)).Select(g => new { Value = g.IdGrupo, Text = g.grupo }).OrderBy(g => g.Text).ToList();
            return Json(result);
        }

        [HttpGet]
        public JsonResult GetGradosByCarreraAndEspecialidad(int? idCarrera, int? idEspecialidad, int? idGrupo = null, int? idTurno = null)
        {
            var vinc = db.GetVincSegAdmins(1, idCarrera, idEspecialidad, idTurno, null, idGrupo);
            var ids = vinc.Select(v => v.IdGrado).Distinct().ToList();
            var result = grados.Where(g => ids.Contains(g.IdGrado)).Select(g => new { Value = g.IdGrado, Text = g.grado }).OrderBy(g => g.Text).ToList();
            return Json(result);
        }

        [HttpGet]
        public JsonResult GetTurnosByCarreraAndEspecialidad(int? idCarrera, int? idEspecialidad, int? idGrupo = null, int? idGrado = null)
        {
            var vinc = db.GetVincSegAdmins(1, idCarrera, idEspecialidad, null, idGrado, idGrupo);
            var ids = vinc.Select(v => v.IdTurno).Distinct().ToList();
            var result = turnos.Where(t => ids.Contains(t.IdTurno)).Select(t => new { Value = t.IdTurno, Text = t.turno }).OrderBy(t => t.Text).ToList();
            return Json(result);
        }

        [HttpPost]
        public IActionResult AceptarDocumento(int idSeguimientoAdministrativo, string matricula, string campo)
        {
            int res = db.SetSeguimientoAdministrativo(idSeguimientoAdministrativo, matricula, campo, 1);
            if (res > 0)
            {
                var segAdmin = db.GetSeguimientoAdministrativos(0).FirstOrDefault(x => x.Matricula == matricula);
                var fecha = GetFechaDocumento(segAdmin, campo);
                return Json(new { success = true, fecha = fecha != DateTime.MinValue ? fecha.ToString("dd/MM/yyyy HH:mm") : null });
            }
            return Json(new { success = false });
        }

        [HttpPost]
        public IActionResult RechazarDocumento(int idSeguimientoAdministrativo, string matricula, string campo)
        {
            int res = db.SetSeguimientoAdministrativo(idSeguimientoAdministrativo, matricula, campo.ToLower(), 2);
            if (res > 0)
            {
                Task.Run(() => {
                    try
                    {
                        var seg = db.GetSeguimientoAdministrativos(0).FirstOrDefault(x => x.Matricula == matricula);
                        string nom = GetNombreArchivo(seg, campo);
                        if (!string.IsNullOrEmpty(nom))
                        {
                            string gen = seg.Año?.Replace(" ", "_") ?? "SinGeneracion";
                            string car = seg.Nombre?.Replace(" ", "_") ?? "SinCarrera";
                            string gra = seg.Grado?.Replace(" ", "_") ?? "SinGrado";
                            string path = Path.Combine(_env.WebRootPath, "Media", "DocumentosAlumnos", gen, car, gra, seg.Matricula, nom);
                            if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
                            db.SetNombreArchivo(idSeguimientoAdministrativo, matricula, campo.ToLower(), null);
                        }
                        _mongo.EliminarDocumentoAlumno(matricula, campo);
                    }
                    catch { }
                });
                return Json(new { success = true });
            }
            return Json(new { success = false });
        }

        [HttpGet]
        public JsonResult VerificarArchivos(string matricula)
        {
            var seg = db.GetSeguimientoAdministrativos(0).FirstOrDefault(x => x.Matricula == matricula);
            if (seg == null) return Json(new { hayArchivos = false });
            string gen = seg.Año?.Replace(" ", "_") ?? "SinGeneracion";
            string car = seg.Nombre?.Replace(" ", "_") ?? "SinCarrera";
            string gra = seg.Grado?.Replace(" ", "_") ?? "SinGrado";
            string path = Path.Combine(_env.WebRootPath, "Media", "DocumentosAlumnos", gen, car, gra, seg.Matricula);
            if (!Directory.Exists(path)) return Json(new { hayArchivos = false });
            var count = Directory.GetFiles(path).Length;
            return Json(new { hayArchivos = count > 0, cantidad = count });
        }

        public IActionResult DescargarArchivos(string matricula)
        {
            var seg = db.GetSeguimientoAdministrativos(0).FirstOrDefault(x => x.Matricula == matricula);
            if (seg == null) return NotFound();
            string gen = seg.Año?.Replace(" ", "_") ?? "SinGeneracion";
            string car = seg.Nombre?.Replace(" ", "_") ?? "SinCarrera";
            string gra = seg.Grado?.Replace(" ", "_") ?? "SinGrado";
            string path = Path.Combine(_env.WebRootPath, "Media", "DocumentosAlumnos", gen, car, gra, seg.Matricula);
            if (!Directory.Exists(path)) return NotFound();
            var archivos = Directory.GetFiles(path);
            var ms = new MemoryStream();
            using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, true))
            {
                foreach (var f in archivos) zip.CreateEntryFromFile(f, Path.GetFileName(f));
            }
            ms.Position = 0;
            return File(ms.ToArray(), "application/zip", $"Docs_{matricula}.zip");
        }

        public IActionResult DescargarDocumento(string matricula, string tipo)
        {
            var seg = db.GetSeguimientoAdministrativos(0).FirstOrDefault(x => x.Matricula == matricula);
            string nom = GetNombreArchivo(seg, tipo);
            if (string.IsNullOrEmpty(nom)) return NotFound();
            string gen = seg.Año?.Replace(" ", "_") ?? "SinGeneracion";
            string car = seg.Nombre?.Replace(" ", "_") ?? "SinCarrera";
            string gra = seg.Grado?.Replace(" ", "_") ?? "SinGrado";
            string path = Path.Combine(_env.WebRootPath, "Media", "DocumentosAlumnos", gen, car, gra, seg.Matricula, nom);
            return PhysicalFile(path, "application/pdf", nom);
        }

        private string GetNombreArchivo(SeguimientoAdministrativo s, string t) => t.ToLower() switch
        {
            "cv" => s.cv_nombreArchivo,
            "cvig" => s.cvIG_nombreArchivo,
            "sf" => s.sf_nombreArchivo,
            "cpa" => s.cpa_nombreArchivo,
            "caa" => s.caa_nombreArchivo,
            "re" => s.re_nombreArchivo,
            "dic" => s.dic_nombreArchivo,
            "prot" => s.prot_nombreArchivo,
            "rp" => s.rp_nombreArchivo,
            "cta" => s.cta_nombreArchivo,
            _ => null
        };

        private DateTime GetFechaDocumento(SeguimientoAdministrativo s, string t) => t.ToLower() switch
        {
            "cv" => s.cv_fecha,
            "cvig" => s.cvIG_fecha,
            "sf" => s.sf_fecha,
            "cpa" => s.cpa_fecha,
            "caa" => s.caa_fecha,
            "re" => s.re_fecha,
            "dic" => s.dic_fecha,
            "prot" => s.prot_fecha,
            "rp" => s.rp_fecha,
            "cta" => s.cta_fecha,
            _ => DateTime.MinValue
        };

        // Métodos CRUD vacíos obligatorios
        public IActionResult Details(int id) => View();
        public IActionResult Create() => View();
        [HttpPost] public IActionResult Create(IFormCollection c) => RedirectToAction("Index");
        public IActionResult Edit(int id) => View();
        [HttpPost] public IActionResult Edit(int id, IFormCollection c) => RedirectToAction("Index");
        public IActionResult Delete(int IdSeguimientoAdministrativo, string matricula)
        {
            if (db.SetSeguimientoAdministrativo(IdSeguimientoAdministrativo, matricula, "", 3) > 0) return View("Index", db.GetSeguimientoAdministrativos(0));
            return RedirectToAction("Index");
        }
        [HttpPost] public IActionResult Delete(int id, IFormCollection c) => RedirectToAction("Index");

        [HttpPost]
        public JsonResult EliminarSeguimientoYCPA(int idSeguimientoAdministrativo, string matricula)
        {
            int resSeg = db.SetSeguimientoAdministrativo(idSeguimientoAdministrativo, matricula, "", 3);
            int idCPA = db.GetIdCPA_Mat(matricula);
            bool delCPA = idCPA > 0 && db.DeleteCPA(idCPA);
            return Json(new { success = resSeg > 0, eliminadoCPA = delCPA, message = resSeg > 0 ? "Correcto" : "Error" });
        }
    }
}