using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EstadiasUTTNCore.Models
{
    // Esta clase representa los datos que se enviarán al DataTables en formato JSON.
    // Solo contiene las propiedades que la tabla necesita mostrar.
    public class UsuarioViewModel
    {
        public int IdUsuario { get; set; }
        public string NombreCompleto { get; set; }
        public string Username { get; set; } // Matrícula
        public string CorreoElectronico { get; set; }
        public string Perfil { get; set; } // Nombre del perfil, no el ID
        public string Carrera { get; set; } // Nombre de la carrera
    }
}