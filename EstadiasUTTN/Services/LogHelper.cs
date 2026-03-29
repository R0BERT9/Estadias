using EstadiasUTTN.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EstadiasUTTN.Services
{
    public class LogHelper
    {
        public static void RegistrarLogCambioUsuario(Usuario anterior, Usuario nuevo, string tipoCambio, string usuarioEditor)
        {
            var log = new UsuarioLogModel
            {
                IdUsuarioModificado = nuevo.IdUsuario,
                CamposModificados = new List<string>(),
                ValorAnterior = new Dictionary<string, object>(),
                ValorNuevo = new Dictionary<string, object>(), 
                UsuarioQueHizoElCambio = usuarioEditor,
                FechaHora = DateTime.Now,
                TipoDeCambio = tipoCambio
            };

            void Comparar(string campo, object valAnterior, object valNuevo)
            {
                if ((valAnterior == null && valNuevo != null) || (valAnterior != null && !valAnterior.Equals(valNuevo)))

                {
                    log.CamposModificados.Add(campo);
                    log.ValorAnterior[campo] = valAnterior;
                    log.ValorNuevo[campo] = valNuevo;
                }
            }

            Comparar("Nombre", anterior.Nombre, nuevo.Nombre);
            Comparar("Paterno", anterior.Paterno, nuevo.Paterno);
            Comparar("Materno", anterior.Materno, nuevo.Materno);
            Comparar("Username", anterior.Username, nuevo.Username);
            Comparar("CorreoElectronico", anterior.CorreoElectronico, nuevo.CorreoElectronico);
            Comparar("Contrasena", anterior.Contraseña, nuevo.Contraseña);
            Comparar("IdPerfil", anterior.IdPerfil, nuevo.IdPerfil);
            Comparar("IdArea", anterior.IdArea, nuevo.IdArea);

            if (log.CamposModificados.Count > 0 || tipoCambio != "Update") // Siempre guarda Insert/Delete
            {
                var mongo = new MongoDbContext();
                mongo.UsuarioLogs.InsertOne(log);
            }
        }

    }
}