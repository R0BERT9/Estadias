using Microsoft.AspNetCore.Mvc;
using EstadiasUTTNCore.Models;
using EstadiasUTTNCore.ViewModel;
using System.IO.Compression;

namespace EstadiasUTTNCore.Controllers
{
    [Route("[controller]")]
    public class SeguimientoAdministrativoController : Controller
    {
        private readonly DBConnection db;
        private readonly IWebHostEnvironment env;
        private readonly MongoDBConnection _mongo;

        public SeguimientoAdministrativoController(DBConnection _db, IWebHostEnvironment _env, MongoDBConnection mongo)
        {
            db = _db;
            env = _env;
            _mongo = mongo;
        }

        private int GetArea()
        {
            return HttpContext.Session.GetInt32("Area") ?? 0;
        }

        private List<SeguimientoAdministrativo> GetLista()
        {
            return db.GetSeguimientoAdministrativos(GetArea());
        }

        // ============================
        // INDEX GET
        // ============================
        [HttpGet]
        public IActionResult Index()
        {
            int idarea = GetArea();

            ViewBag.Grupos = db.GetGrupos();
            ViewBag.Carreras = db.GetCarrera();
            ViewBag.Areas = db.GetAreas();
            ViewBag.Turnos = db.GetTurnos();
            ViewBag.Grados = db.GetGrados();
            ViewBag.UsuarioArea = idarea;

            return View(GetLista());
        }

        // ============================
        // FILTRAR
        // ============================
        [HttpPost("FiltrarSeguimiento")]
        public IActionResult FiltrarSeguimiento(int? idCarrera, int? idArea, int? idTurno, int? idGrado, int? idGrupo, string busqueda = "")
        {
            int idarea = GetArea();

            if (idarea > 0 && (!idCarrera.HasValue || idCarrera == 0))
                idCarrera = idarea;

            var vinc = db.GetVincSegAdmins(1, idCarrera, idArea, idTurno, idGrado, idGrupo);

            if (idGrupo.HasValue && idGrupo > 0)
                vinc = vinc.Where(v => v.IdGrupo == idGrupo).ToList();

            if (idArea.HasValue && idArea > 0)
                vinc = vinc.Where(v => v.IdArea == idArea).ToList();

            var matriculas = vinc.Select(v => v.Username).Distinct().ToList();

            var lista = GetLista();

            var filtrados = new List<SeguimientoAdministrativo>();

            foreach (var m in matriculas)
            {
                var seg = lista.FirstOrDefault(x => x.Username == m);

                if (seg != null)
                {
                    if (string.IsNullOrEmpty(busqueda) ||
                        seg.Username.Contains(busqueda, StringComparison.OrdinalIgnoreCase) ||
                        seg.NombreAlumno.Contains(busqueda, StringComparison.OrdinalIgnoreCase) ||
                        seg.Paterno.Contains(busqueda, StringComparison.OrdinalIgnoreCase) ||
                        seg.Materno.Contains(busqueda, StringComparison.OrdinalIgnoreCase))
                    {
                        filtrados.Add(seg);
                    }
                }
            }

            ViewBag.Grupos = db.GetGrupos();
            ViewBag.Carreras = db.GetCarrera();
            ViewBag.Areas = db.GetAreas();
            ViewBag.Turnos = db.GetTurnos();
            ViewBag.Grados = db.GetGrados();
            ViewBag.UsuarioArea = idarea;

            ViewBag.SelectedCarrera = idCarrera;
            ViewBag.SelectedArea = idArea;
            ViewBag.SelectedTurno = idTurno;
            ViewBag.SelectedGrado = idGrado;
            ViewBag.SelectedGrupo = idGrupo;
            ViewBag.SearchText = busqueda;

            return View("Index", filtrados);
        }

        // ============================
        // INDEX POST
        // ============================
        [HttpPost]
        public IActionResult Index(int IdSeguimientoAdministrativo, string matricula, string campo)
        {
            int res = db.SetSeguimientoAdministrativo(IdSeguimientoAdministrativo, matricula, campo, 1);
            return View(GetLista());
        }

        // ============================
        // ADD STATUS
        // ============================
        [HttpPost("AddDocumentStatus")]
        public IActionResult AddDocumentStatus(int IdSeguimientoAdministrativo, string matricula, string campo)
        {
            int res = db.SetSeguimientoAdministrativo(IdSeguimientoAdministrativo, matricula, campo, 1);
            var seg = GetLista().FirstOrDefault(x => x.Matricula == matricula);
            return Json(seg);
        }

        // ============================
        // REMOVE STATUS
        // ============================
        [HttpPost("RemoveDocumentStatus")]
        public IActionResult RemoveDocumentStatus(int IdSeguimientoAdministrativo, string matricula, string campo)
        {
            int res = db.SetSeguimientoAdministrativo(IdSeguimientoAdministrativo, matricula, campo, 2);
            var seg = GetLista().FirstOrDefault(x => x.Matricula == matricula);
            return Json(seg);
        }

        // ============================
        // VER DOCUMENTO
        // ============================
        [HttpGet("VerDocumento")]
        public IActionResult VerDocumento(string matricula, string tipo)
        {
            var seg = GetLista().FirstOrDefault(x => x.Matricula == matricula);
            if (seg == null) return NotFound();

            string archivo = GetNombreArchivo(seg, tipo);
            if (archivo == null) return NotFound();

            string path = BuildPath(seg, archivo);

            if (!System.IO.File.Exists(path))
                return NotFound();

            return PhysicalFile(path, "application/pdf");
        }

        // ============================
        // VERIFICAR ARCHIVOS
        // ============================
        [HttpGet("VerificarArchivos")]
        public IActionResult VerificarArchivos(string matricula)
        {
            var seg = GetLista().FirstOrDefault(x => x.Matricula == matricula);
            if (seg == null)
                return Json(new { hayArchivos = false });

            string folder = BuildFolder(seg);

            if (!Directory.Exists(folder))
                return Json(new { hayArchivos = false });

            var files = Directory.GetFiles(folder);

            return Json(new { hayArchivos = files.Length > 0, cantidad = files.Length });
        }

        // ============================
        // DESCARGAR ZIP
        // ============================
        [HttpGet("DescargarArchivos")]
        public IActionResult DescargarArchivos(string matricula)
        {
            var seg = GetLista().FirstOrDefault(x => x.Matricula == matricula);
            if (seg == null) return NotFound();

            string folder = BuildFolder(seg);
            if (!Directory.Exists(folder)) return NotFound();

            var files = Directory.GetFiles(folder);

            using var memory = new MemoryStream();

            using (var zip = new ZipArchive(memory, ZipArchiveMode.Create, true))
            {
                foreach (var file in files)
                {
                    var entry = zip.CreateEntry(Path.GetFileName(file));
                    using var stream = entry.Open();
                    using var fs = System.IO.File.OpenRead(file);
                    fs.CopyTo(stream);
                }
            }

            return File(memory.ToArray(), "application/zip", $"docs_{matricula}.zip");
        }

        // ============================
        // DESCARGAR DOCUMENTO
        // ============================
        [HttpGet("DescargarDocumento")]
        public IActionResult DescargarDocumento(string matricula, string tipo)
        {
            var seg = GetLista().FirstOrDefault(x => x.Matricula == matricula);
            if (seg == null) return NotFound();

            string archivo = GetNombreArchivo(seg, tipo);
            if (archivo == null) return NotFound();

            string path = BuildPath(seg, archivo);

            return PhysicalFile(path, "application/pdf", archivo);
        }

        // ============================
        // ACEPTAR
        // ============================
        [HttpPost("AceptarDocumento")]
        public IActionResult AceptarDocumento(int id, string matricula, string campo)
        {
            int res = db.SetSeguimientoAdministrativo(id, matricula, campo, 1);
            return Json(new { success = res > 0 });
        }

        // ============================
        // RECHAZAR
        // ============================
        [HttpPost("RechazarDocumento")]
        public IActionResult RechazarDocumento(int id, string matricula, string campo)
        {
            int res = db.SetSeguimientoAdministrativo(id, matricula, campo, 2);
            return Json(new { success = res > 0 });
        }

        // ============================
        // DELETE
        // ============================
        [HttpGet("Delete")]
        public IActionResult Delete(int IdSeguimientoAdministrativo, string matricula)
        {
            db.SetSeguimientoAdministrativo(IdSeguimientoAdministrativo, matricula, "", 3);
            return View("Index", GetLista());
        }

        // ============================
        // ELIMINAR COMPLETO
        // ============================
        [HttpPost("EliminarSeguimientoYCPA")]
        public IActionResult EliminarSeguimientoYCPA(int idSeguimientoAdministrativo, string matricula)
        {
            int resSeg = db.SetSeguimientoAdministrativo(idSeguimientoAdministrativo, matricula, "", 3);
            int idCPA = db.GetIdCPA_Mat(matricula);

            bool eliminadoCPA = false;

            if (idCPA > 0)
                eliminadoCPA = db.DeleteCPA(idCPA);

            return Json(new
            {
                success = resSeg > 0,
                eliminadoCPA
            });
        }

        // ============================
        // HELPERS
        // ============================
        private string BuildFolder(SeguimientoAdministrativo seg)
        {
            return Path.Combine(env.WebRootPath,
                "Media",
                "DocumentosAlumnos",
                Clean(seg.Año),
                Clean(seg.Nombre),
                Clean(seg.Grado),
                seg.Matricula);
        }

        private string BuildPath(SeguimientoAdministrativo seg, string file)
        {
            return Path.Combine(BuildFolder(seg), file);
        }

        private string Clean(string text)
        {
            return string.IsNullOrWhiteSpace(text) ? "NA" : text.Replace(" ", "_");
        }

        private string GetNombreArchivo(SeguimientoAdministrativo s, string t)
        {
            return t.ToLower() switch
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
        }
    }
}