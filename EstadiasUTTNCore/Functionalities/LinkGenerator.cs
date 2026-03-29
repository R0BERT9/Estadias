using System;
using Microsoft.Extensions.Configuration;

namespace EstadiasUTTNCore.Functionalities
{
    public static class LinkGenerator
    {
        private static string _domain = "";
        private static string _subDomain = "";
        private static string _port = "";

        public static void Initialize(IConfiguration config)
        {
            _domain = config["LinkConfig:CookieDomain"] ?? "";
            _subDomain = config["LinkConfig:SubDomain"] ?? "";
            _port = config["LinkConfig:Port"] ?? "";
        }

        public static string Create(string subDomain, string viewPath)
        {
            string portStr = string.IsNullOrEmpty(_port) ? "" : $":{_port}";

            // Si estamos en localhost, ignoramos el subdominio para que no salga "loginlocalhost"
            if (_domain == "localhost")
            {
                return $"https://{_domain}{portStr}/{viewPath}";
            }

            // Para producción: añade el punto si el subdominio no está vacío
            string sub = string.IsNullOrEmpty(subDomain) ? "" : $"{subDomain}.";
            return $"https://{sub}{_domain}{portStr}/{viewPath}";
        }

        public static string Create(string viewPath)
        {
            return Create(_subDomain, viewPath);
        }
    }
}