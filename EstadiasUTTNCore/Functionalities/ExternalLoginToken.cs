using EstadiasUTTNCore.Models.GestionUsuarios;
using Microsoft.EntityFrameworkCore; // CAMBIO: Para EF Core
using System;
using System.Linq;

namespace EstadiasUTTNCore.Functionalities
{
    public class ExternalLoginToken
    {
        // En .NET 10, pasamos el contexto como parámetro para que use la misma conexión
        public static string Save(usuarios_model_db db, string data)
        {
            if (string.IsNullOrEmpty(data)) return null;

            string token = Guid.NewGuid().ToString("N");

            // Guardar en la tabla de Sesiones que ya limpiamos
            db.Sesiones.Add(new Sesion
            {
                Clave = token,
                Valor = data // Aquí podrías usar Cypher.Encrypt(data) si quieres más seguridad
            });

            db.SaveChanges();

            return token;
        }

        public static string Consume(usuarios_model_db db, string token)
        {
            if (string.IsNullOrEmpty(token)) return null;

            // Buscamos el token en SQL Server
            var sesion = db.Sesiones.FirstOrDefault(x => x.Clave == token);

            // Token no encontrado
            if (sesion == null)
                return null;

            try
            {
                // Usamos la clase Cypher que acabamos de modernizar
                string id = Cypher.Decrypt(sesion.Valor);

                // Borramos el token para que no se use dos veces (Seguridad)
                db.Sesiones.Remove(sesion);
                db.SaveChanges();

                // Verificar si ya expiró (recuerda que el modelo Sesion le pone 3 min en el constructor)
                if (DateTime.Now > sesion.Caducidad)
                    return null;

                return id;
            }
            catch
            {
                return null;
            }
        }
    }
}