using System.Web;
using System.Web.Optimization;

namespace EstadiasUTTN
{
    public class BundleConfig
    {
        // Para obtener más información sobre las uniones, visite https://go.microsoft.com/fwlink/?LinkId=301862
        public static void RegisterBundles(BundleCollection bundles)
        {
            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
                        "~/Scripts/jquery-{version}.js"));

            bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
                        "~/Scripts/jquery.validate*"));

            // Utilice la versión de desarrollo de Modernizr para desarrollar y obtener información. De este modo, estará
            // para la producción, use la herramienta de compilación disponible en https://modernizr.com para seleccionar solo las pruebas que necesite.
            bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
                        "~/Scripts/modernizr-*"));

            bundles.Add(new ScriptBundle("~/bundles/bootstrap").Include(
                      "~/Scripts/bootstrap.js"));
            bundles.Add(new ScriptBundle("~/bundles/datatablesjs").Include(
                      "~/DataTables/datatables.min.js",
                      "~/DataTables/Buttons-1.6.5/js/buttons.bootstrap4.min.js"));

            bundles.Add(new StyleBundle("~/Content/css").Include(
                      "~/Content/bootstrap.css",
                      "~/EstadiasUTTN/Content/site.css"));
            bundles.Add(new StyleBundle("~/bundles/datatablescss").Include(
                      "~/DataTables/datatables.min.css",
                      "~/DataTables/Buttons-1.6.5/css/buttons.bootstrap4.min.css"));
        }
    }
}
