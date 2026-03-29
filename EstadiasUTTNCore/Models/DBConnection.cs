using EstadiasUTTNCore.ViewModel;
using Microsoft.Data.SqlClient; // CAMBIO: Usamos Microsoft.Data.SqlClient
using Microsoft.Extensions.Configuration; // CAMBIO: Para leer el appsettings.json
using System.Data;
using System.Diagnostics;

namespace EstadiasUTTNCore.Models
{
    public class DBConnection
    {

        private readonly string _connString;
        private readonly string _connStringTutorias;
        private readonly string _connStringGestionUsuarios;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public DBConnection(IConfiguration configuration, IHttpContextAccessor httpContextAccessor)
        {
            _connString = configuration.GetConnectionString("estadias_model_db");
            _connStringGestionUsuarios = configuration.GetConnectionString("usuarios_model_db");
            // Asegúrate de agregar esta en tu appsettings.json
            _connStringTutorias = configuration.GetConnectionString("tutorias_db");

            _httpContextAccessor = httpContextAccessor;
        }


        private SqlConnection GetConnection() => new SqlConnection(_connString);
        private SqlConnection GetConnectionUsuarios() => new SqlConnection(_connStringGestionUsuarios);
        private SqlConnection GetConnectionTutorias() => new SqlConnection(_connStringTutorias);

        public Usuario Login(string user, string contra)
        {

            string sql = "SELECT * FROM Usuario1 WHERE (Username=@user) AND (Contraseña=@pass)";
            using (var conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();

            cmd.Parameters.AddWithValue("@user", user);
            cmd.Parameters.AddWithValue("@pass", contra);
                using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                    Usuario usuario = new Usuario();
            while (dr.Read())
            {
                usuario.IdUsuario = dr.GetInt32(0);
                usuario.IdPerfil = dr.GetInt32(1);
                usuario.Nombre = dr.GetString(2);
                usuario.Paterno = dr.GetString(3);
                usuario.Materno = dr.GetString(4);
                usuario.Username = dr.GetString(5);
                usuario.Contraseña = dr.GetString(6);
                usuario.CorreoElectronico = dr.GetString(7);
            }
                    return usuario;
                }
            }
        }
        public int SetSeguimientoAdministrativo(int idSeguimientoAdministrativo, string matricula, string campo, int op)
        {
            int res = 0;

            // Usamos 'using' para asegurar que la conexión y el comando se cierren solos
            using (var connection = GetConnection())
            using (SqlCommand cmd = new SqlCommand("SP_SetSeguimientoAdministrativo", connection))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // Agregamos los parámetros
                cmd.Parameters.AddWithValue("@idSegAdmin", idSeguimientoAdministrativo);
                cmd.Parameters.AddWithValue("@matricula", matricula);
                cmd.Parameters.AddWithValue("@campo", campo);
                cmd.Parameters.AddWithValue("@op", op);

                try
                {
                    connection.Open();

                    // ExecuteScalar devuelve la primera columna de la primera fila (el ID generado o resultado del SP)
                    object a = cmd.ExecuteScalar();

                    if (a != null && a != DBNull.Value)
                    {
                        res = Convert.ToInt32(a);
                    }
                }
                catch (Exception ex)
                {
                    // Logueamos el error en la consola de salida de Visual Studio para debuguear
                    Debug.WriteLine("Error en SetSeguimientoAdministrativo: " + ex.Message);
                    res = 0;
                }
                // No hace falta connection.Close() porque el 'using' lo hace por ti al llegar a la llave
            }

            return res;
        }

        public ProgresoUsuarioPlataforma GetProgresoUsuarioPlataforma(string matricula)
        {
            ProgresoUsuarioPlataforma PUP = new ProgresoUsuarioPlataforma();

            using (var connection = GetConnection())
            using (SqlCommand cmd = new SqlCommand("SP_GetProgresoUsuarioPlataforma", connection))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@matricula", matricula ?? (object)DBNull.Value);


                try
                {
                    connection.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            // Mantenemos tu lógica de validación de nulos (muy necesaria en este SP)
                            PUP.IdCPA = !dr.IsDBNull(0) ? dr.GetInt32(0) : 0;
                            PUP.IdAvance = !dr.IsDBNull(1) ? dr.GetInt32(1) : 0;
                            PUP.IdSeguimiento = !dr.IsDBNull(2) ? dr.GetInt32(2) : 0;
                            PUP.IdUsuario = !dr.IsDBNull(3) ? dr.GetInt32(3) : 0;
                            PUP.Username = !dr.IsDBNull(4) ? dr.GetString(4) : string.Empty;
                            PUP.IdArea = !dr.IsDBNull(5) ? dr.GetInt32(5) : 0;
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Logueamos para que no andes a ciegas si falla en el servidor
                    Debug.WriteLine($"Error en GetProgreso (Mat: {matricula}): {ex.Message}");
                    throw; // Re-lanzamos para que el Controller decida qué mostrar
                }
            }
            return PUP;
        }
        //public int SetCPA(CPA cpa, int opcion)
        //{
        //    int res = 0;
        //    try
        //    {
        //        string sql = "SP_SetCPA";
        //        SqlCommand cmd = new SqlCommand(sql, conn);
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        cmd.Parameters.AddWithValue("@idcpa", cpa.IdCPA);
        //        cmd.Parameters.AddWithValue("@nombre", cpa.Nombre);
        //        cmd.Parameters.AddWithValue("@idarea", cpa.IdArea);
        //        cmd.Parameters.AddWithValue("@nombreempresa", cpa.NombreEmpresa);
        //        cmd.Parameters.AddWithValue("@nombreempresario", cpa.NombreEmpresario);
        //        cmd.Parameters.AddWithValue("@puestoempresario", cpa.PuestoEmpresario);
        //        cmd.Parameters.AddWithValue("@idgrado", cpa.IdGrado);
        //        cmd.Parameters.AddWithValue("@idgrupo", cpa.IdGrupo);
        //        cmd.Parameters.AddWithValue("@idturno", cpa.IdTurno);
        //        cmd.Parameters.AddWithValue("@idusuario", cpa.IdUsuario);
        //        cmd.Parameters.AddWithValue("@celular", cpa.Celular);
        //        cmd.Parameters.AddWithValue("@telefono", cpa.Telefono);
        //        cmd.Parameters.AddWithValue("@nss", cpa.NSS);
        //        cmd.Parameters.AddWithValue("@curp", cpa.CURP);
        //        cmd.Parameters.AddWithValue("@correoelectronico", cpa.CorreoElectronico);
        //        cmd.Parameters.AddWithValue("@idperiodo", cpa.IdPeriodo);
        //        cmd.Parameters.AddWithValue("@idaño", cpa.IdAño);
        //        cmd.Parameters.AddWithValue("@op", opcion);
        //        conn.Open();
        //        cmd.ExecuteNonQuery();
        //        conn.Close();
        //        res = 1;


        //    }
        //    catch (Exception ex)
        //    {
        //        res = 0;
        //    }
        //    return res;
        //}
        public List<EstadiasUTTNCore.Models.GestionUsuarios.Alumno> GetAlumnos()
        {
            var lista = new List<EstadiasUTTNCore.Models.GestionUsuarios.Alumno>();

            // Usamos la conexión específica para Gestión de Usuarios definida en el constructor
            using (var connection = GetConnectionUsuarios())
            using (SqlCommand cmd = new SqlCommand("SELECT IdAlumno, Nombre, ApellidoPaterno, ApellidoMaterno, Matricula, Contrasena, CorreoElectronico, IdCarrera, Cuatrimestre, RegistradoEstadias, Habilitado, FechaRegistro, FechaSesion, MicrosoftIdentifier, TokenSesion FROM Alumnos", connection))
            {
                try
                {
                    connection.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            var alumno = new EstadiasUTTNCore.Models.GestionUsuarios.Alumno
                            {
                                // Mantenemos tus índices originales (0 a 14)
                                IdAlumno = dr.GetInt32(0),
                                Nombre = dr.IsDBNull(1) ? string.Empty : dr.GetString(1),
                                ApellidoPaterno = dr.IsDBNull(2) ? string.Empty : dr.GetString(2),
                                ApellidoMaterno = dr.IsDBNull(3) ? string.Empty : dr.GetString(3),
                                Matricula = dr.IsDBNull(4) ? string.Empty : dr.GetString(4),
                                Contrasena = dr.IsDBNull(5) ? string.Empty : dr.GetString(5),
                                CorreoElectronico = dr.IsDBNull(6) ? string.Empty : dr.GetString(6),
                                IdCarrera = dr.IsDBNull(7) ? 0 : dr.GetInt32(7),
                                Cuatrimestre = dr.IsDBNull(8) ? 0 : dr.GetInt32(8),
                                RegistradoEstadias = dr.IsDBNull(9) ? false : dr.GetBoolean(9),
                                Habilitado = dr.IsDBNull(10) ? false : dr.GetBoolean(10),

                                // Manejo de fechas nuleables corregido para EF Core / .NET 10
                                FechaRegistro = dr.IsDBNull(11) ? (DateTime?)null : dr.GetDateTime(11),
                                FechaSesion = dr.IsDBNull(12) ? (DateTime?)null : dr.GetDateTime(12),

                                // Strings nuleables
                                MicrosoftIdentifier = dr.IsDBNull(13) ? null : dr.GetString(13),
                                TokenSesion = dr.IsDBNull(14) ? null : dr.GetString(14)
                            };
                            lista.Add(alumno);
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Logueamos el error para saber qué falló en la consulta masiva
                    Debug.WriteLine("Error en GetAlumnos: " + ex.Message);
                    lista = new List<EstadiasUTTNCore.Models.GestionUsuarios.Alumno>();
                }
                // No es necesario el bloque finally con conn.Close() porque el 'using' se encarga
            }
            return lista;
        }

        public bool ActualizarEstadoDocumento(int idSolicitud, string tipo, bool estado)
        {
            try
            {
                string campo = "";
                // Mantenemos tu lógica de Switch para mapear el tipo de documento a la columna de SQL
                switch (tipo?.Trim().ToLower())
                {
                    case "cv":
                        campo = "EstadoCVEspañol";
                        break;
                    case "cvig":
                        campo = "EstadoCVIngles";
                        break;
                    case "sf":
                        campo = "EstadoSeguroFacultativo";
                        break;
                    default:
                        return false;
                }

                // Usamos interpolación solo para el nombre de la columna (campo)
                // Pero usamos parámetros (@) para los valores por seguridad (evita Inyección SQL)
                string sql = $"UPDATE Solicitud SET {campo} = @estado WHERE IdSolicitud = @idSolicitud";

                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@estado", estado);
                    cmd.Parameters.AddWithValue("@idSolicitud", idSolicitud);

                    connection.Open();
                    int rows = cmd.ExecuteNonQuery();
                    // Al salir del bloque 'using', la conexión se cierra automáticamente
                    return rows > 0;
                }
            }
            catch (Exception ex)
            {
                // Logueamos el error para saber si falló por conexión o por falta de la columna
                Debug.WriteLine($"Error en ActualizarEstadoDocumento: {ex.Message}");
                return false;
            }
        }

        public List<Solicitud> getSolicitudesFiltered(int? idn = null, int? ide = null, int? idc = null, int? idgrado = null, int? idgrupo = null, int? currentOp = 0)
        {
            List<Solicitud> objLista = new List<Solicitud>();

            // Usamos GetConnection() para estadias_model_db
            using (var connection = GetConnection())
            using (SqlCommand cmd = new SqlCommand("SP_GetSolicitudFiltered", connection))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // Manejo de parámetros nulos para SQL Server
                cmd.Parameters.AddWithValue("idc", (object)idc ?? DBNull.Value);
                cmd.Parameters.AddWithValue("idn", (object)idn ?? DBNull.Value);
                cmd.Parameters.AddWithValue("ide", (object)ide ?? DBNull.Value);
                cmd.Parameters.AddWithValue("idgrado", (object)idgrado ?? DBNull.Value);
                cmd.Parameters.AddWithValue("idgrupo", (object)idgrupo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("currentOp", (object)currentOp ?? DBNull.Value);

                try
                {
                    connection.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            Solicitud Alumnos = new Solicitud();

                            // Mantenemos tu lógica de mapeo con dr["NombreColumna"]
                            Alumnos.IdUsuario = Convert.ToInt32(dr["IdUsuario"]);
                            Alumnos.Nombre = dr["Nombre"]?.ToString() ?? "";
                            Alumnos.Paterno = dr["Paterno"]?.ToString() ?? "";
                            Alumnos.Materno = dr["Materno"]?.ToString() ?? "";
                            Alumnos.Username = dr["Username"]?.ToString() ?? "";
                            Alumnos.CorreoElectronico = dr["CorreoElectronico"]?.ToString() ?? "";
                            Alumnos.NombreNivel = dr["NombreNivel"]?.ToString() ?? "";
                            Alumnos.NombreEstado = dr["NombreEstado"]?.ToString() ?? "";
                            Alumnos.IdSolicitud = Convert.ToInt32(dr["IdSolicitud"]);
                            Alumnos.CV_español_ruta = dr["CV_español_ruta"]?.ToString() ?? "";
                            Alumnos.CV_ingles_ruta = dr["CV_ingles_ruta"]?.ToString() ?? "";
                            Alumnos.Preferencias = dr["Preferencias"]?.ToString() ?? "";
                            Alumnos.NombreGrado = dr["Grado"]?.ToString() ?? "";
                            Alumnos.NombreGrupo = dr["Grupo"]?.ToString() ?? "";
                            Alumnos.Carrera = dr["Area"]?.ToString() ?? "";
                            Alumnos.Periodo = dr["Periodo"]?.ToString() ?? "";
                            Alumnos.IdGrado = dr["IdGrado"] != DBNull.Value ? Convert.ToInt32(dr["IdGrado"]) : 0;
                            Alumnos.IdGrupo = dr["IdGrupo"] != DBNull.Value ? Convert.ToInt32(dr["IdGrupo"]) : 0;
                            Alumnos.IdNivel = dr["IdNivel"] != DBNull.Value ? Convert.ToInt32(dr["IdNivel"]) : 0;
                            Alumnos.IdEstado = dr["IdEstado"] != DBNull.Value ? Convert.ToInt32(dr["IdEstado"]) : 0;
                            Alumnos.IdPeriodo = dr["IdPeriodo"] != DBNull.Value ? Convert.ToInt32(dr["IdPeriodo"]) : 0;
                            Alumnos.IdCarrera = dr["IdArea"] != DBNull.Value ? Convert.ToInt32(dr["IdArea"]) : 0;
                            Alumnos.Año = dr["Año"] != DBNull.Value ? Convert.ToInt32(dr["Año"]) : 0;
                            Alumnos.Observaciones = dr["Observaciones"]?.ToString() ?? "";

                            // Estados de documentos (Bools nuleables)
                            Alumnos.EstadoCVEspañol = dr["EstadoCVEspañol"] as bool?;
                            Alumnos.EstadoCVIngles = dr["EstadoCVIngles"] as bool?;
                            Alumnos.EstadoSeguroFacultativo = dr["EstadoSeguroFacultativo"] as bool?;

                            // Manejo de Notas con validación de existencia de columna
                            try
                            {
                                Alumnos.Notas = dr["Notas"] != DBNull.Value ? dr["Notas"].ToString() : "";
                            }
                            catch
                            {
                                Alumnos.Notas = "";
                            }

                            Alumnos.Constancia_IMSS_ruta = dr["Constancia_IMSS_ruta"]?.ToString() ?? "";

                            objLista.Add(Alumnos);
                        }
                    }

                    // Nota: He dejado el foreach de notas igual, pero en .NET 10 
                    // sería más rápido traer las notas ya unidas en el SP_GetSolicitudFiltered 
                    // para evitar hacer una consulta extra por cada alumno.
                    foreach (var alumno in objLista)
                    {
                        alumno.Notas = ObtenerNotasPorSolicitud(alumno.IdSolicitud);
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Error en getSolicitudesFiltered: {ex.Message}");
                }
            }
            return objLista;
        }

        public Usuario GetUsuarioById(int idUsuario)
        {
            Usuario usuario = null;
            try
            {
                string sql = "SELECT * FROM Usuario1 WHERE IdUsuario = @IdUsuario";

                // Usamos la conexión gestionada por el constructor
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
                    connection.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            usuario = new Usuario();
                            usuario.IdUsuario = Convert.ToInt32(dr["IdUsuario"]);
                            usuario.IdPerfil = Convert.ToInt32(dr["IdPerfil"]);
                            usuario.Nombre = dr["Nombre"]?.ToString() ?? "";
                            usuario.Paterno = dr["Paterno"]?.ToString() ?? "";
                            usuario.Materno = dr["Materno"]?.ToString() ?? "";
                            usuario.Username = dr["Username"]?.ToString() ?? "";
                            usuario.Contraseña = dr["Contraseña"]?.ToString() ?? "";
                            usuario.CorreoElectronico = dr["CorreoElectronico"]?.ToString() ?? "";
                            usuario.IdArea = Convert.ToInt32(dr["IdArea"]);

                            // Forma moderna y segura de leer el Identificador de Microsoft
                            int ordinalMS = dr.GetOrdinal("MicrosoftIdentifier");
                            if (!dr.IsDBNull(ordinalMS))
                            {
                                usuario.MicrosoftIdentifier = dr.GetString(ordinalMS);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en GetUsuarioById: " + ex.Message);
            }
            // No hace falta el bloque finally para cerrar la conexión gracias al 'using'

            return usuario;
        }


        // Método para obtener datos de teléfono desde Tutorias
        public (string celular, string telefono) GetTelefonosByMatricula(string matricula)
        {
            string celular = "";
            string telefono = "";

            // Usamos la conexión específica para la base de datos de Tutorías
            using (var connection = GetConnectionTutorias())
            using (SqlCommand cmd = new SqlCommand("SELECT Celular, Telefono FROM DatosPersonales WHERE Matricula = @matricula", connection))
            {
                cmd.Parameters.AddWithValue("@matricula", matricula ?? (object)DBNull.Value);

                try
                {
                    connection.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            // Usamos el operador de coalescencia para evitar nulos
                            celular = dr["Celular"]?.ToString() ?? "";
                            telefono = dr["Telefono"]?.ToString() ?? "";
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Error en GetTelefonos (Mat: {matricula}): {ex.Message}");
                }
                // El 'using' cierra la conexión automáticamente, no hace falta el finally
            }

            return (celular, telefono);
        }


        // Método para obtener Colonia y Ciudad desde Tutorias
        public (string colonia, string ciudad) GetColoniaCiudadByMatricula(string matricula)
        {
            string colonia = "";
            string ciudad = "";

            // Consulta con saltos de línea limpios para mejor legibilidad en el código
            string sql = @"
        SELECT 
            c.Nombre as NombreColonia,
            ci.Nombre as NombreCiudad
        FROM DatosPersonales dp
        LEFT JOIN Colonias c ON dp.IdColonia = c.Id
        LEFT JOIN Ciudads ci ON dp.IdCiudad = ci.Id
        WHERE dp.Matricula = @matricula";

            using (var connection = GetConnectionTutorias())
            using (SqlCommand cmd = new SqlCommand(sql, connection))
            {
                // Validamos que la matrícula no sea nula antes de enviarla a SQL
                cmd.Parameters.AddWithValue("@matricula", (object)matricula ?? DBNull.Value);

                try
                {
                    connection.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            // Usamos el operador de coalescencia ?? para asegurar que nunca regrese null a la vista
                            colonia = dr["NombreColonia"]?.ToString() ?? "";
                            ciudad = dr["NombreCiudad"]?.ToString() ?? "";
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Error en GetColoniaCiudad (Mat: {matricula}): {ex.Message}");
                }
            }

            return (colonia, ciudad);
        }

        public string GetMicrosoftIdentifierByMatricula(string matricula)
        {
            string identifier = null;

            // Mantenemos tu consulta original filtrando nulos
            string query = @"SELECT MicrosoftIdentifier 
                     FROM dbo.Alumnos 
                     WHERE Matricula = @Matricula AND MicrosoftIdentifier IS NOT NULL;";

            // Usamos la conexión dedicada a Gestión de Usuarios
            using (var connection = GetConnectionUsuarios())
            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@Matricula", (object)matricula ?? DBNull.Value);

                try
                {
                    connection.Open();
                    // ExecuteScalar es ideal aquí porque solo esperamos un valor único (el ID)
                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        identifier = result.ToString();
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("Error al buscar MicrosoftIdentifier: " + ex.Message);
                }
                // No hace falta cerrar manualmente, el 'using' limpia la conexión al terminar
            }
            return identifier;
        }

        public EstadiasUTTNCore.Models.GestionUsuarios.Alumno GetAlumnoByMatricula(string matricula)
        {
            EstadiasUTTNCore.Models.GestionUsuarios.Alumno alumno = null;
            try
            {
                string sql = "SELECT * FROM Alumnos WHERE Matricula = @Matricula";

                // Usamos la conexión dedicada a Gestión de Usuarios
                using (var connection = GetConnectionUsuarios())
                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@Matricula", (object)matricula ?? DBNull.Value);
                    connection.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            alumno = new EstadiasUTTNCore.Models.GestionUsuarios.Alumno
                            {
                                // Usamos el operador ?. y ?? para proteger contra nulos de SQL
                                Nombre = dr["Nombre"]?.ToString() ?? string.Empty,
                                ApellidoPaterno = dr["ApellidoPaterno"]?.ToString() ?? string.Empty,
                                ApellidoMaterno = dr["ApellidoMaterno"]?.ToString() ?? string.Empty,
                                CorreoElectronico = dr["CorreoElectronico"]?.ToString() ?? string.Empty,

                                // MicrosoftIdentifier: validación robusta para nulos
                                MicrosoftIdentifier = dr.IsDBNull(dr.GetOrdinal("MicrosoftIdentifier"))
                                    ? null
                                    : dr["MicrosoftIdentifier"].ToString(),

                                // IdCarrera: Conversión segura
                                IdCarrera = dr["IdCarrera"] != DBNull.Value ? Convert.ToInt32(dr["IdCarrera"]) : 0
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en GetAlumnoByMatricula: " + ex.Message);
            }
            // El 'using' se encarga de cerrar la conexión, eliminamos el bloque finally manual

            return alumno;
        }

        // Método para obtener los parques seleccionados por solicitud como string
        public string GetParquesSeleccionadosBySolicitud(int idSolicitud)
        {
            string parquesSeleccionados = "";
            try
            {
                string sql = @"SELECT pi.NombreParque 
                       FROM SolicitudParques sp
                       INNER JOIN ParquesIndustriales pi ON sp.IdParque = pi.IdParque
                       WHERE sp.IdSolicitud = @IdSolicitud
                       ORDER BY sp.Prioridad";

                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@IdSolicitud", idSolicitud);
                    connection.Open();

                    List<string> parques = new List<string>();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            parques.Add(dr.GetString(0));
                        }
                    }
                    parquesSeleccionados = parques.Count > 0 ? string.Join(", ", parques) : "";
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en GetParquesSeleccionados: " + ex.Message);
                parquesSeleccionados = "";
            }
            return parquesSeleccionados;
        }


        // Método para actualizar las notas de una solicitud
        public bool ActualizarNotas(int idSolicitud, string notas)
        {
            try
            {
                string sql = "UPDATE Solicitud SET Notas = @Notas WHERE IdSolicitud = @IdSolicitud";

                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                    // Protegemos contra nulos
                    cmd.Parameters.AddWithValue("@Notas", (object)notas ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@IdSolicitud", idSolicitud);

                    connection.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en ActualizarNotas: " + ex.Message);
                return false;
            }
        }

        // Método mejorado para obtener solicitudes con datos de teléfono, colonia y ciudad
        public List<Solicitud> getSolicitudesFilteredWithPhones(int? idn = null, int? ide = null, int? idc = null, int? idgrado = null, int? idgrupo = null, int? currentOp = 0)
        {
            // Reutilizamos el método de filtrado que ya modernizamos antes
            List<Solicitud> objLista = getSolicitudesFiltered(idn, ide, idc, idgrado, idgrupo, currentOp);

            foreach (var solicitud in objLista)
            {
                // Traemos datos de la base de datos de Tutorías
                var (celular, telefono) = GetTelefonosByMatricula(solicitud.Username);
                var (colonia, ciudad) = GetColoniaCiudadByMatricula(solicitud.Username);

                solicitud.Celular = celular;
                solicitud.Telefono = telefono;
                solicitud.NombreColonia = colonia;
                solicitud.NombreCiudad = ciudad;

                // Traemos los parques de la tabla relacional de Estadías
                var parques = GetParquesSeleccionadosBySolicitud(solicitud.IdSolicitud);
                solicitud.ParquesSeleccionados = !string.IsNullOrWhiteSpace(parques) ? parques : "";
            }

            return objLista;
        }

        public int SetNombreArchivo(int idSegAdmin, string matricula, string campo, string nombreArchivo)
        {
            int res = 0;
            try
            {
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_SetNombreArchivo", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idSegAdmin", idSegAdmin);
                    cmd.Parameters.AddWithValue("@matricula", matricula);
                    cmd.Parameters.AddWithValue("@campo", campo);
                    cmd.Parameters.AddWithValue("@nombreArchivo", (object)nombreArchivo ?? DBNull.Value);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                    res = 1;
                }
            }
            catch { res = 0; }
            return res;
        }

        public int setSolicitud(Solicitud objsolicitud, int op, int? ids = null, int? idu = null)
        {
            int res = 0;
            try
            {
                // Usamos la conexión inyectada
                using (var connection = GetConnection())
                {
                    connection.Open();

                    if (op != 3 && objsolicitud == null)
                        throw new ArgumentNullException(nameof(objsolicitud), "La solicitud no puede ser nula.");

                    // Lógica de RequiereAyuda
                    int req = 0;
                    if (op != 3 && objsolicitud != null)
                    {
                        req = objsolicitud.RequiereAyuda;
                        if (req == 0)
                        {
                            if (objsolicitud.IdEstado == 2) req = 1;
                            else if (objsolicitud.IdEstado == 3) req = 2;
                        }
                    }

                    // Validación estructural de la tabla
                    bool existeRequiereAyuda = false;
                    using (var chk = new SqlCommand(
                        "SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Solicitud') AND name = 'RequiereAyuda'", connection))
                    {
                        var val = chk.ExecuteScalar();
                        existeRequiereAyuda = val != null && val != DBNull.Value;
                    }

                    switch (op)
                    {
                        case 1: // --- CREATE ---
                            string sqlInsert = existeRequiereAyuda
                                ? @"INSERT INTO Solicitud (IdUsuario, IdEstado, IdNivel, RequiereAyuda, Preferencias, Fecha, IdPeriodo, IdAño, CV_español_ruta, CV_ingles_ruta, IdGrado, IdGrupo, Constancia_IMSS_ruta, Observaciones, Matricula) 
                            VALUES (@IdUsuario, @IdEstado, @IdNivel, @RequiereAyuda, @Preferencias, @Fecha, @IdPeriodo, @IdAño, @CV_español_ruta, @CV_ingles_ruta, @IdGrado, @IdGrupo, @Constancia_IMSS_ruta, @Observaciones, @Matricula); 
                            SELECT SCOPE_IDENTITY();"
                                : @"INSERT INTO Solicitud (IdUsuario, IdEstado, IdNivel, Preferencias, Fecha, IdPeriodo, IdAño, CV_español_ruta, CV_ingles_ruta, IdGrado, IdGrupo, Constancia_IMSS_ruta, Observaciones, Matricula) 
                            VALUES (@IdUsuario, @IdEstado, @IdNivel, @Preferencias, @Fecha, @IdPeriodo, @IdAño, @CV_español_ruta, @CV_ingles_ruta, @IdGrado, @IdGrupo, @Constancia_IMSS_ruta, @Observaciones, @Matricula); 
                            SELECT SCOPE_IDENTITY();";

                            using (SqlCommand cmdInsert = new SqlCommand(sqlInsert, connection))
                            {
                                cmdInsert.Parameters.AddWithValue("@IdUsuario", idu ?? 0);
                                cmdInsert.Parameters.AddWithValue("@IdEstado", objsolicitud.IdEstado ?? 1);
                                cmdInsert.Parameters.AddWithValue("@IdNivel", objsolicitud.IdNivel ?? 1);
                                if (existeRequiereAyuda) cmdInsert.Parameters.AddWithValue("@RequiereAyuda", req);
                                cmdInsert.Parameters.AddWithValue("@Preferencias", objsolicitud.Preferencias ?? "");
                                cmdInsert.Parameters.AddWithValue("@Fecha", DateTime.Now.Date);
                                cmdInsert.Parameters.AddWithValue("@IdPeriodo", objsolicitud.IdPeriodo != 0 ? objsolicitud.IdPeriodo : 1);
                                cmdInsert.Parameters.AddWithValue("@IdAño", DateTime.Now.Year - 2020);
                                cmdInsert.Parameters.AddWithValue("@CV_español_ruta", objsolicitud.CV_español_ruta ?? "");
                                cmdInsert.Parameters.AddWithValue("@CV_ingles_ruta", objsolicitud.CV_ingles_ruta ?? "");
                                cmdInsert.Parameters.AddWithValue("@IdGrado", objsolicitud.IdGrado ?? 1);
                                cmdInsert.Parameters.AddWithValue("@IdGrupo", objsolicitud.IdGrupo ?? 1);
                                cmdInsert.Parameters.AddWithValue("@Constancia_IMSS_ruta", objsolicitud.Constancia_IMSS_ruta ?? "");
                                cmdInsert.Parameters.AddWithValue("@Observaciones", objsolicitud.Observaciones ?? "");
                                cmdInsert.Parameters.AddWithValue("@Matricula", objsolicitud.Username ?? "");

                                var result = cmdInsert.ExecuteScalar();
                                if (result != null) res = Convert.ToInt32(result);
                            }
                            break;

                        case 2: // --- UPDATE ---
                            string sqlUpdate = existeRequiereAyuda
                                ? @"UPDATE Solicitud SET IdEstado=@IdEstado, IdNivel=@IdNivel, RequiereAyuda=@RequiereAyuda, Preferencias=@Preferencias, CV_español_ruta=@CV_español_ruta, CV_ingles_ruta=@CV_ingles_ruta, IdGrado=@IdGrado, IdGrupo=@IdGrupo, Constancia_IMSS_ruta=@Constancia_IMSS_ruta, Observaciones=@Observaciones, EstadoCVEspañol=@EstadoCVEspañol, EstadoCVIngles=@EstadoCVIngles, EstadoSeguroFacultativo=@EstadoSeguroFacultativo WHERE IdSolicitud=@IdSolicitud"
                                : @"UPDATE Solicitud SET IdEstado=@IdEstado, IdNivel=@IdNivel, Preferencias=@Preferencias, CV_español_ruta=@CV_español_ruta, CV_ingles_ruta=@CV_ingles_ruta, IdGrado=@IdGrado, IdGrupo=@IdGrupo, Constancia_IMSS_ruta=@Constancia_IMSS_ruta, Observaciones=@Observaciones, EstadoCVEspañol=@EstadoCVEspañol, EstadoCVIngles=@EstadoCVIngles, EstadoSeguroFacultativo=@EstadoSeguroFacultativo WHERE IdSolicitud=@IdSolicitud";

                            using (SqlCommand cmdUpdate = new SqlCommand(sqlUpdate, connection))
                            {
                                cmdUpdate.Parameters.AddWithValue("@IdEstado", objsolicitud.IdEstado ?? 1);
                                cmdUpdate.Parameters.AddWithValue("@IdNivel", objsolicitud.IdNivel ?? 1);
                                if (existeRequiereAyuda) cmdUpdate.Parameters.AddWithValue("@RequiereAyuda", req);
                                cmdUpdate.Parameters.AddWithValue("@Preferencias", objsolicitud.Preferencias ?? "");
                                cmdUpdate.Parameters.AddWithValue("@CV_español_ruta", objsolicitud.CV_español_ruta ?? "");
                                cmdUpdate.Parameters.AddWithValue("@CV_ingles_ruta", objsolicitud.CV_ingles_ruta ?? "");
                                cmdUpdate.Parameters.AddWithValue("@IdGrado", objsolicitud.IdGrado ?? 1);
                                cmdUpdate.Parameters.AddWithValue("@IdGrupo", objsolicitud.IdGrupo ?? 1);
                                cmdUpdate.Parameters.AddWithValue("@Constancia_IMSS_ruta", objsolicitud.Constancia_IMSS_ruta ?? "");
                                cmdUpdate.Parameters.AddWithValue("@Observaciones", objsolicitud.Observaciones ?? "");
                                cmdUpdate.Parameters.AddWithValue("@IdSolicitud", ids);
                                cmdUpdate.Parameters.AddWithValue("@EstadoCVEspañol", (object)objsolicitud.EstadoCVEspañol ?? DBNull.Value);
                                cmdUpdate.Parameters.AddWithValue("@EstadoCVIngles", (object)objsolicitud.EstadoCVIngles ?? DBNull.Value);
                                cmdUpdate.Parameters.AddWithValue("@EstadoSeguroFacultativo", (object)objsolicitud.EstadoSeguroFacultativo ?? DBNull.Value);

                                cmdUpdate.ExecuteNonQuery();
                                res = ids ?? 0;
                            }
                            break;

                        case 3: // --- DELETE ---
                            using (SqlCommand cmdDelete = new SqlCommand("DELETE FROM Solicitud WHERE IdSolicitud = @IdSolicitud", connection))
                            {
                                cmdDelete.Parameters.AddWithValue("@IdSolicitud", ids);
                                cmdDelete.ExecuteNonQuery();
                            }
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en setSolicitud: " + ex.Message);
                throw;
            }
            return res;
        }
        public List<IndexVM> GetIndex()
        {
            List<IndexVM> index = new List<IndexVM>();
            try
            {
                // Usamos GetConnection() para asegurar que usemos la cadena de estadias_model_db
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_GetCPAIndex", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    connection.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            // Usamos una sintaxis de inicialización más moderna y limpia
                            index.Add(new IndexVM
                            {
                                IdCPA = dr.GetInt32(0),
                                Nombre = dr.IsDBNull(1) ? string.Empty : dr.GetString(1),
                                area = dr.IsDBNull(2) ? string.Empty : dr.GetString(2),
                                grado = dr.IsDBNull(3) ? string.Empty : dr.GetString(3),
                                grupo = dr.IsDBNull(4) ? string.Empty : dr.GetString(4),
                                turno = dr.IsDBNull(5) ? string.Empty : dr.GetString(5)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Logueamos el error para debuguear en la consola de Visual Studio
                Debug.WriteLine("Error en GetIndex: " + ex.Message);
                // Devolvemos la lista vacía para que la vista no truene (null reference)
            }

            return index;
        }

        public List<PDF> GetIndex2()
        {
            List<PDF> index = new List<PDF>();
            try
            {
                // Usamos la conexión gestionada por el constructor
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_GetCPA2", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    connection.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            // Usamos inicialización de objetos para que sea más legible
                            index.Add(new PDF
                            {
                                IdCPA = dr.GetInt32(0),
                                Nombre = dr.IsDBNull(1) ? string.Empty : dr.GetString(1),
                                area = dr.IsDBNull(2) ? string.Empty : dr.GetString(2),
                                NombreEmpresa = dr.IsDBNull(3) ? string.Empty : dr.GetString(3),
                                NombreEmpresario = dr.IsDBNull(4) ? string.Empty : dr.GetString(4),
                                PuestoEmpresario = dr.IsDBNull(5) ? string.Empty : dr.GetString(5),
                                grado = dr.IsDBNull(6) ? string.Empty : dr.GetString(6),
                                grupo = dr.IsDBNull(7) ? string.Empty : dr.GetString(7),
                                turno = dr.IsDBNull(8) ? string.Empty : dr.GetString(8),
                                IdUsuario = dr.IsDBNull(9) ? string.Empty : dr.GetString(9),
                                Celular = dr.IsDBNull(10) ? string.Empty : dr.GetString(10),
                                Telefono = dr.IsDBNull(11) ? string.Empty : dr.GetString(11),
                                NSS = dr.IsDBNull(12) ? string.Empty : dr.GetString(12),
                                CURP = dr.IsDBNull(13) ? string.Empty : dr.GetString(13),
                                CorreoElectronico = dr.IsDBNull(14) ? string.Empty : dr.GetString(14),
                                descripcion = dr.IsDBNull(15) ? string.Empty : dr.GetString(15),
                                descripcion2 = dr.IsDBNull(16) ? string.Empty : dr.GetString(16),
                                DirectorNombre = dr.IsDBNull(17) ? string.Empty : dr.GetString(17),
                                DirectorCarrera = dr.IsDBNull(18) ? string.Empty : dr.GetString(18)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log para identificar qué dato está rompiendo la lectura si ocurre un error
                Debug.WriteLine("Error en GetIndex2 (PDF Data): " + ex.Message);
            }

            return index;
        }
        public List<IndexVM> GetCPADetails()
        {
            List<IndexVM> lista = new List<IndexVM>();
            try
            {
                // Usamos GetConnection() para eliminar el error "The name 'conn' does not exist"
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_GetCPAIndex", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    connection.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new IndexVM
                            {
                                IdCPA = dr.GetInt32(0),
                                Nombre = dr.IsDBNull(1) ? "" : dr.GetString(1),
                                area = dr.IsDBNull(2) ? "" : dr.GetString(2),
                                grado = dr.IsDBNull(3) ? "" : dr.GetString(3),
                                grupo = dr.IsDBNull(4) ? "" : dr.GetString(4),
                                turno = dr.IsDBNull(5) ? "" : dr.GetString(5)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en GetCPADetails: " + ex.Message);
            }

            return lista;
        }
        public List<IndexVM> GetCPADetails(int Area)
        {
            List<IndexVM> lista = new List<IndexVM>();
            try
            {
                // Usamos GetConnection() inyectada
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_GetCPAIndex", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // CAMBIO CLAVE: Pasar el parámetro de forma segura
                    cmd.Parameters.AddWithValue("@idarea", Area);

                    connection.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new IndexVM
                            {
                                IdCPA = dr.GetInt32(0),
                                Nombre = dr.IsDBNull(1) ? string.Empty : dr.GetString(1),
                                area = dr.IsDBNull(2) ? string.Empty : dr.GetString(2),
                                grado = dr.IsDBNull(3) ? string.Empty : dr.GetString(3),
                                grupo = dr.IsDBNull(4) ? string.Empty : dr.GetString(4),
                                turno = dr.IsDBNull(5) ? string.Empty : dr.GetString(5)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error en GetCPADetails por Area ({Area}): {ex.Message}");
            }

            return lista;
        }

        //public List<TI> GetTI(int Area)
        //{
        //    List<TI> lista = new List<TI>();
        //    try
        //    {
        //        string sql = "SPP_TI @idarea = " + Area;
        //        SqlCommand cmd = new SqlCommand(sql, conn);
        //        conn.Open();
        //        SqlDataReader dr = cmd.ExecuteReader();
        //        TI cpadetails;
        //        while (dr.Read())
        //        {
        //            cpadetails = new TI();
        //            cpadetails.IdCPA = dr.GetInt32(0);
        //            cpadetails.Nombre = dr.GetString(1);
        //            cpadetails.area = dr.GetString(2);
        //            cpadetails.NombreEmpresa = dr.GetString(3);
        //            cpadetails.NombreEmpresario = dr.GetString(4);
        //            cpadetails.PuestoEmpresario = dr.GetString(5);
        //            cpadetails.grado = dr.GetString(6);
        //            cpadetails.grupo = dr.GetString(7);
        //            cpadetails.turno = dr.GetString(8);
        //            cpadetails.IdUsuario = dr.GetString(9);
        //            cpadetails.Celular = dr.GetString(10);
        //            cpadetails.Telefono = dr.GetString(11);
        //            cpadetails.NSS = dr.GetString(12);
        //            cpadetails.CURP = dr.GetString(13);
        //            cpadetails.CorreoElectronico = dr.GetString(14);
        //            cpadetails.descripcion = dr.GetString(15);
        //            cpadetails.descripcion2 = dr.GetString(16);
        //            cpadetails.DirectorNombre = dr.GetString(17);
        //            cpadetails.DirectorCarrera = dr.GetString(18);
        //            cpadetails.periodo = dr.GetString(19);
        //            cpadetails.año = dr.GetString(20);
        //            lista.Add(cpadetails);
        //        }
        //        conn.Close();
        //    }
        //    catch (Exception ex)
        //    {
        //        //index = new List<IndexVM>();
        //    }
        //    finally
        //    {
        //        conn.Close();
        //    }
        //    return lista;
        //}

        public List<TI> GetTI()
        {
            List<TI> lista = new List<TI>();
            try
            {
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SPP_TI", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    connection.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new TI
                            {
                                IdCPA = dr.GetInt32(0),
                                Nombre = dr.IsDBNull(1) ? "" : dr.GetString(1),
                                area = dr.IsDBNull(2) ? "" : dr.GetString(2),
                                NombreEmpresa = dr.IsDBNull(3) ? "" : dr.GetString(3),
                                NombreEmpresario = dr.IsDBNull(4) ? "" : dr.GetString(4),
                                PuestoEmpresario = dr.IsDBNull(5) ? "" : dr.GetString(5),
                                grado = dr.IsDBNull(6) ? "" : dr.GetString(6),
                                grupo = dr.IsDBNull(7) ? "" : dr.GetString(7),
                                turno = dr.IsDBNull(8) ? "" : dr.GetString(8),
                                IdUsuario = dr.IsDBNull(9) ? "" : dr.GetString(9),
                                Celular = dr.IsDBNull(10) ? "" : dr.GetString(10),
                                Telefono = dr.IsDBNull(11) ? "" : dr.GetString(11),
                                NSS = dr.IsDBNull(12) ? "" : dr.GetString(12),
                                CURP = dr.IsDBNull(13) ? "" : dr.GetString(13),
                                CorreoElectronico = dr.IsDBNull(14) ? "" : dr.GetString(14),
                                descripcion = dr.IsDBNull(15) ? "" : dr.GetString(15),
                                descripcion2 = dr.IsDBNull(16) ? "" : dr.GetString(16),
                                DirectorNombre = dr.IsDBNull(17) ? "" : dr.GetString(17),
                                DirectorCarrera = dr.IsDBNull(18) ? "" : dr.GetString(18),
                                periodo = dr.IsDBNull(19) ? "" : dr.GetString(19),
                                año = dr.IsDBNull(20) ? "" : dr.GetString(20)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en GetTI: " + ex.Message);
            }
            return lista;
        }

        public List<CPACarrera> GetCPACarrera(int idarea)
        {
            List<CPACarrera> lista = new List<CPACarrera>();
            try
            {
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SPP_CPACarrera", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idArea", idarea);
                    connection.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new CPACarrera
                            {
                                IdCPA = dr.GetInt32(0),
                                Nombre = dr.IsDBNull(1) ? "" : dr.GetString(1),
                                area = dr.IsDBNull(2) ? "" : dr.GetString(2),
                                NombreEmpresa = dr.IsDBNull(3) ? "" : dr.GetString(3),
                                NombreEmpresario = dr.IsDBNull(4) ? "" : dr.GetString(4),
                                PuestoEmpresario = dr.IsDBNull(5) ? "" : dr.GetString(5),
                                grado = dr.IsDBNull(6) ? "" : dr.GetString(6),
                                grupo = dr.IsDBNull(7) ? "" : dr.GetString(7),
                                turno = dr.IsDBNull(8) ? "" : dr.GetString(8),
                                IdUsuario = dr.IsDBNull(9) ? "" : dr.GetString(9),
                                Celular = dr.IsDBNull(10) ? "" : dr.GetString(10),
                                Telefono = dr.IsDBNull(11) ? "" : dr.GetString(11),
                                NSS = dr.IsDBNull(12) ? "" : dr.GetString(12),
                                CURP = dr.IsDBNull(13) ? "" : dr.GetString(13),
                                CorreoElectronico = dr.IsDBNull(14) ? "" : dr.GetString(14),
                                descripcion = dr.IsDBNull(15) ? "" : dr.GetString(15),
                                descripcion2 = dr.IsDBNull(16) ? "" : dr.GetString(16),
                                DirectorNombre = dr.IsDBNull(17) ? "" : dr.GetString(17),
                                DirectorCarrera = dr.IsDBNull(18) ? "" : dr.GetString(18),
                                periodo = dr.IsDBNull(19) ? "" : dr.GetString(19),
                                año = dr.IsDBNull(20) ? "" : dr.GetString(20)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error en GetCPACarrera ({idarea}): " + ex.Message);
            }
            return lista;
        }

        public List<TI> GetHistTI(int ida, int idp)
        {
            List<TI> lista = new List<TI>();
            try
            {
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_HistorialCPA_TI", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idperiodo", idp);
                    cmd.Parameters.AddWithValue("@idaño", ida);

                    connection.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new TI
                            {
                                IdCPA = dr.GetInt32(0),
                                Nombre = dr.IsDBNull(1) ? "" : dr.GetString(1),
                                area = dr.IsDBNull(2) ? "" : dr.GetString(2),
                                NombreEmpresa = dr.IsDBNull(3) ? "" : dr.GetString(3),
                                NombreEmpresario = dr.IsDBNull(4) ? "" : dr.GetString(4),
                                PuestoEmpresario = dr.IsDBNull(5) ? "" : dr.GetString(5),
                                grado = dr.IsDBNull(6) ? "" : dr.GetString(6),
                                grupo = dr.IsDBNull(7) ? "" : dr.GetString(7),
                                turno = dr.IsDBNull(8) ? "" : dr.GetString(8),
                                IdUsuario = dr.IsDBNull(9) ? "" : dr.GetString(9),
                                Celular = dr.IsDBNull(10) ? "" : dr.GetString(10),
                                Telefono = dr.IsDBNull(11) ? "" : dr.GetString(11),
                                NSS = dr.IsDBNull(12) ? "" : dr.GetString(12),
                                CURP = dr.IsDBNull(13) ? "" : dr.GetString(13),
                                CorreoElectronico = dr.IsDBNull(14) ? "" : dr.GetString(14),
                                descripcion = dr.IsDBNull(15) ? "" : dr.GetString(15),
                                descripcion2 = dr.IsDBNull(16) ? "" : dr.GetString(16),
                                DirectorNombre = dr.IsDBNull(17) ? "" : dr.GetString(17),
                                DirectorCarrera = dr.IsDBNull(18) ? "" : dr.GetString(18),
                                periodo = dr.IsDBNull(19) ? "" : dr.GetString(19),
                                año = dr.IsDBNull(20) ? "" : dr.GetString(20)
                            });
                        }
                    }
                }
            }
            catch (Exception ex) { Debug.WriteLine("Error en GetHistTI: " + ex.Message); }
            return lista;
        }

        public List<CPACarrera> GetHistCPACarrera(int idarea, int? ida, int? idp)
        {
            List<CPACarrera> lista = new List<CPACarrera>();
            try
            {
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_HistorialCPA_Carrera", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idarea", idarea);
                    cmd.Parameters.AddWithValue("@idperiodo", (object)idp ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@idaño", (object)ida ?? DBNull.Value);

                    connection.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new CPACarrera
                            {
                                IdCPA = dr.GetInt32(0),
                                Nombre = dr.IsDBNull(1) ? "" : dr.GetString(1),
                                area = dr.IsDBNull(2) ? "" : dr.GetString(2),
                                NombreEmpresa = dr.IsDBNull(3) ? "" : dr.GetString(3),
                                NombreEmpresario = dr.IsDBNull(4) ? "" : dr.GetString(4),
                                PuestoEmpresario = dr.IsDBNull(5) ? "" : dr.GetString(5),
                                grado = dr.IsDBNull(6) ? "" : dr.GetString(6),
                                grupo = dr.IsDBNull(7) ? "" : dr.GetString(7),
                                turno = dr.IsDBNull(8) ? "" : dr.GetString(8),
                                IdUsuario = dr.IsDBNull(9) ? "" : dr.GetString(9),
                                Celular = dr.IsDBNull(10) ? "" : dr.GetString(10),
                                Telefono = dr.IsDBNull(11) ? "" : dr.GetString(11),
                                NSS = dr.IsDBNull(12) ? "" : dr.GetString(12),
                                CURP = dr.IsDBNull(13) ? "" : dr.GetString(13),
                                CorreoElectronico = dr.IsDBNull(14) ? "" : dr.GetString(14),
                                descripcion = dr.IsDBNull(15) ? "" : dr.GetString(15),
                                descripcion2 = dr.IsDBNull(16) ? "" : dr.GetString(16),
                                DirectorNombre = dr.IsDBNull(17) ? "" : dr.GetString(17),
                                DirectorCarrera = dr.IsDBNull(18) ? "" : dr.GetString(18),
                                periodo = dr.IsDBNull(19) ? "" : dr.GetString(19),
                                año = dr.IsDBNull(20) ? "" : dr.GetString(20)
                            });
                        }
                    }
                }
            }
            catch (Exception ex) { Debug.WriteLine("Error en GetHistCPACarrera: " + ex.Message); }
            return lista;
        }

        public List<PRO> GetHistPRO(int ida, int idp)
        {
            List<PRO> lista = new List<PRO>();
            try
            {
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_HistorialCPA_PRO", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idperiodo", idp);
                    cmd.Parameters.AddWithValue("@idaño", ida);

                    connection.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new PRO
                            {
                                IdCPA = dr.GetInt32(0),
                                Nombre = dr.IsDBNull(1) ? "" : dr.GetString(1),
                                area = dr.IsDBNull(2) ? "" : dr.GetString(2),
                                NombreEmpresa = dr.IsDBNull(3) ? "" : dr.GetString(3),
                                NombreEmpresario = dr.IsDBNull(4) ? "" : dr.GetString(4),
                                PuestoEmpresario = dr.IsDBNull(5) ? "" : dr.GetString(5),
                                grado = dr.IsDBNull(6) ? "" : dr.GetString(6),
                                grupo = dr.IsDBNull(7) ? "" : dr.GetString(7),
                                turno = dr.IsDBNull(8) ? "" : dr.GetString(8),
                                IdUsuario = dr.IsDBNull(9) ? "" : dr.GetString(9),
                                Celular = dr.IsDBNull(10) ? "" : dr.GetString(10),
                                Telefono = dr.IsDBNull(11) ? "" : dr.GetString(11),
                                NSS = dr.IsDBNull(12) ? "" : dr.GetString(12),
                                CURP = dr.IsDBNull(13) ? "" : dr.GetString(13),
                                CorreoElectronico = dr.IsDBNull(14) ? "" : dr.GetString(14),
                                descripcion = dr.IsDBNull(15) ? "" : dr.GetString(15),
                                descripcion2 = dr.IsDBNull(16) ? "" : dr.GetString(16),
                                DirectorNombre = dr.IsDBNull(17) ? "" : dr.GetString(17),
                                DirectorCarrera = dr.IsDBNull(18) ? "" : dr.GetString(18),
                                periodo = dr.IsDBNull(19) ? "" : dr.GetString(19),
                                año = dr.IsDBNull(20) ? "" : dr.GetString(20)
                            });
                        }
                    }
                }
            }
            catch (Exception ex) { Debug.WriteLine("Error en GetHistPRO: " + ex.Message); }
            return lista;
        }

        public List<MAN> GetHistMAN(int ida, int idp)
        {
            List<MAN> lista = new List<MAN>();
            try
            {
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_HistorialCPA_MAN", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idperiodo", idp);
                    cmd.Parameters.AddWithValue("@idaño", ida);

                    connection.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new MAN
                            {
                                IdCPA = dr.GetInt32(0),
                                Nombre = dr.IsDBNull(1) ? "" : dr.GetString(1),
                                area = dr.IsDBNull(2) ? "" : dr.GetString(2),
                                NombreEmpresa = dr.IsDBNull(3) ? "" : dr.GetString(3),
                                NombreEmpresario = dr.IsDBNull(4) ? "" : dr.GetString(4),
                                PuestoEmpresario = dr.IsDBNull(5) ? "" : dr.GetString(5),
                                grado = dr.IsDBNull(6) ? "" : dr.GetString(6),
                                grupo = dr.IsDBNull(7) ? "" : dr.GetString(7),
                                turno = dr.IsDBNull(8) ? "" : dr.GetString(8),
                                IdUsuario = dr.IsDBNull(9) ? "" : dr.GetString(9),
                                Celular = dr.IsDBNull(10) ? "" : dr.GetString(10),
                                Telefono = dr.IsDBNull(11) ? "" : dr.GetString(11),
                                NSS = dr.IsDBNull(12) ? "" : dr.GetString(12),
                                CURP = dr.IsDBNull(13) ? "" : dr.GetString(13),
                                CorreoElectronico = dr.IsDBNull(14) ? "" : dr.GetString(14),
                                descripcion = dr.IsDBNull(15) ? "" : dr.GetString(15),
                                descripcion2 = dr.IsDBNull(16) ? "" : dr.GetString(16),
                                DirectorNombre = dr.IsDBNull(17) ? "" : dr.GetString(17),
                                DirectorCarrera = dr.IsDBNull(18) ? "" : dr.GetString(18),
                                periodo = dr.IsDBNull(19) ? "" : dr.GetString(19),
                                año = dr.IsDBNull(20) ? "" : dr.GetString(20)
                            });
                        }
                    }
                }
            }
            catch (Exception ex) { Debug.WriteLine("Error en GetHistMAN: " + ex.Message); }
            return lista;
        }
        public List<Administracion> GetHistADMIN(int ida, int idp)
        {
            List<Administracion> lista = new List<Administracion>();
            try
            {
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_HistorialCPA_ADMIN", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idperiodo", idp);
                    cmd.Parameters.AddWithValue("@idaño", ida);

                    connection.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Administracion
                            {
                                IdCPA = dr.GetInt32(0),
                                Nombre = dr.IsDBNull(1) ? "" : dr.GetString(1),
                                area = dr.IsDBNull(2) ? "" : dr.GetString(2),
                                NombreEmpresa = dr.IsDBNull(3) ? "" : dr.GetString(3),
                                NombreEmpresario = dr.IsDBNull(4) ? "" : dr.GetString(4),
                                PuestoEmpresario = dr.IsDBNull(5) ? "" : dr.GetString(5),
                                grado = dr.IsDBNull(6) ? "" : dr.GetString(6),
                                grupo = dr.IsDBNull(7) ? "" : dr.GetString(7),
                                turno = dr.IsDBNull(8) ? "" : dr.GetString(8),
                                IdUsuario = dr.IsDBNull(9) ? "" : dr.GetString(9),
                                Celular = dr.IsDBNull(10) ? "" : dr.GetString(10),
                                Telefono = dr.IsDBNull(11) ? "" : dr.GetString(11),
                                NSS = dr.IsDBNull(12) ? "" : dr.GetString(12),
                                CURP = dr.IsDBNull(13) ? "" : dr.GetString(13),
                                CorreoElectronico = dr.IsDBNull(14) ? "" : dr.GetString(14),
                                descripcion = dr.IsDBNull(15) ? "" : dr.GetString(15),
                                descripcion2 = dr.IsDBNull(16) ? "" : dr.GetString(16),
                                DirectorNombre = dr.IsDBNull(17) ? "" : dr.GetString(17),
                                DirectorCarrera = dr.IsDBNull(18) ? "" : dr.GetString(18),
                                periodo = dr.IsDBNull(19) ? "" : dr.GetString(19),
                                año = dr.IsDBNull(20) ? "" : dr.GetString(20)
                            });
                        }
                    }
                }
            }
            catch (Exception ex) { Debug.WriteLine("Error en GetHistADMIN: " + ex.Message); }
            return lista;
        }
        public List<ENE_MECA> GetHistENEMECA(int ida, int idp)
        {
            List<ENE_MECA> lista = new List<ENE_MECA>();
            try
            {
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_HistorialCPA_ENEMECA", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idperiodo", idp);
                    cmd.Parameters.AddWithValue("@idaño", ida);

                    connection.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new ENE_MECA
                            {
                                IdCPA = dr.GetInt32(0),
                                Nombre = dr.IsDBNull(1) ? "" : dr.GetString(1),
                                area = dr.IsDBNull(2) ? "" : dr.GetString(2),
                                NombreEmpresa = dr.IsDBNull(3) ? "" : dr.GetString(3),
                                NombreEmpresario = dr.IsDBNull(4) ? "" : dr.GetString(4),
                                PuestoEmpresario = dr.IsDBNull(5) ? "" : dr.GetString(5),
                                grado = dr.IsDBNull(6) ? "" : dr.GetString(6),
                                grupo = dr.IsDBNull(7) ? "" : dr.GetString(7),
                                turno = dr.IsDBNull(8) ? "" : dr.GetString(8),
                                IdUsuario = dr.IsDBNull(9) ? "" : dr.GetString(9),
                                Celular = dr.IsDBNull(10) ? "" : dr.GetString(10),
                                Telefono = dr.IsDBNull(11) ? "" : dr.GetString(11),
                                NSS = dr.IsDBNull(12) ? "" : dr.GetString(12),
                                CURP = dr.IsDBNull(13) ? "" : dr.GetString(13),
                                CorreoElectronico = dr.IsDBNull(14) ? "" : dr.GetString(14),
                                descripcion = dr.IsDBNull(15) ? "" : dr.GetString(15),
                                descripcion2 = dr.IsDBNull(16) ? "" : dr.GetString(16),
                                DirectorNombre = dr.IsDBNull(17) ? "" : dr.GetString(17),
                                DirectorCarrera = dr.IsDBNull(18) ? "" : dr.GetString(18),
                                periodo = dr.IsDBNull(19) ? "" : dr.GetString(19),
                                año = dr.IsDBNull(20) ? "" : dr.GetString(20)
                            });
                        }
                    }
                }
            }
            catch (Exception ex) { Debug.WriteLine("Error en GetHistENEMECA: " + ex.Message); }
            return lista;
        }
        public List<Mecatronica> GetHistMecatronica(int ida, int idp)
        {
            List<Mecatronica> lista = new List<Mecatronica>();
            try
            {
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_HistorialCPA_Mecatronica", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idperiodo", idp);
                    cmd.Parameters.AddWithValue("@idaño", ida);
                    connection.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Mecatronica
                            {
                                IdCPA = dr.GetInt32(0),
                                Nombre = dr.IsDBNull(1) ? "" : dr.GetString(1),
                                area = dr.IsDBNull(2) ? "" : dr.GetString(2),
                                NombreEmpresa = dr.IsDBNull(3) ? "" : dr.GetString(3),
                                NombreEmpresario = dr.IsDBNull(4) ? "" : dr.GetString(4),
                                PuestoEmpresario = dr.IsDBNull(5) ? "" : dr.GetString(5),
                                grado = dr.IsDBNull(6) ? "" : dr.GetString(6),
                                grupo = dr.IsDBNull(7) ? "" : dr.GetString(7),
                                turno = dr.IsDBNull(8) ? "" : dr.GetString(8),
                                IdUsuario = dr.IsDBNull(9) ? "" : dr.GetString(9),
                                Celular = dr.IsDBNull(10) ? "" : dr.GetString(10),
                                Telefono = dr.IsDBNull(11) ? "" : dr.GetString(11),
                                NSS = dr.IsDBNull(12) ? "" : dr.GetString(12),
                                CURP = dr.IsDBNull(13) ? "" : dr.GetString(13),
                                CorreoElectronico = dr.IsDBNull(14) ? "" : dr.GetString(14),
                                descripcion = dr.IsDBNull(15) ? "" : dr.GetString(15),
                                descripcion2 = dr.IsDBNull(16) ? "" : dr.GetString(16),
                                DirectorNombre = dr.IsDBNull(17) ? "" : dr.GetString(17),
                                DirectorCarrera = dr.IsDBNull(18) ? "" : dr.GetString(18),
                                periodo = dr.IsDBNull(19) ? "" : dr.GetString(19),
                                año = dr.IsDBNull(20) ? "" : dr.GetString(20)
                            });
                        }
                    }
                }
            }
            catch (Exception ex) { Debug.WriteLine("Error en GetHistMecatronica: " + ex.Message); }
            return lista;
        }
        public List<Administracion> GetADMI()
        {
            List<Administracion> lista = new List<Administracion>();
            try
            {
                // Usamos la conexión gestionada por el constructor
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SPP_ADMIN", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    connection.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            // Usamos inicialización directa de objeto para mayor claridad
                            lista.Add(new Administracion
                            {
                                IdCPA = dr.GetInt32(0),
                                Nombre = dr.IsDBNull(1) ? "" : dr.GetString(1),
                                area = dr.IsDBNull(2) ? "" : dr.GetString(2),
                                NombreEmpresa = dr.IsDBNull(3) ? "" : dr.GetString(3),
                                NombreEmpresario = dr.IsDBNull(4) ? "" : dr.GetString(4),
                                PuestoEmpresario = dr.IsDBNull(5) ? "" : dr.GetString(5),
                                grado = dr.IsDBNull(6) ? "" : dr.GetString(6),
                                grupo = dr.IsDBNull(7) ? "" : dr.GetString(7),
                                turno = dr.IsDBNull(8) ? "" : dr.GetString(8),
                                IdUsuario = dr.IsDBNull(9) ? "" : dr.GetString(9),
                                Celular = dr.IsDBNull(10) ? "" : dr.GetString(10),
                                Telefono = dr.IsDBNull(11) ? "" : dr.GetString(11),
                                NSS = dr.IsDBNull(12) ? "" : dr.GetString(12),
                                CURP = dr.IsDBNull(13) ? "" : dr.GetString(13),
                                CorreoElectronico = dr.IsDBNull(14) ? "" : dr.GetString(14),
                                descripcion = dr.IsDBNull(15) ? "" : dr.GetString(15),
                                descripcion2 = dr.IsDBNull(16) ? "" : dr.GetString(16),
                                DirectorNombre = dr.IsDBNull(17) ? "" : dr.GetString(17),
                                DirectorCarrera = dr.IsDBNull(18) ? "" : dr.GetString(18),
                                periodo = dr.IsDBNull(19) ? "" : dr.GetString(19),
                                año = dr.IsDBNull(20) ? "" : dr.GetString(20)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en GetADMI: " + ex.Message);
            }
            // No hace falta connection.Close() manual, el using lo hace por ti
            return lista;
        }
        public List<ENE_MECA> GetENER_MECA()
        {
            List<ENE_MECA> lista = new List<ENE_MECA>();
            try
            {
                // Usamos la conexión gestionada por el constructor
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SPP_ENER_MECA", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    connection.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            // Llenamos la lista con validación de nulos por columna
                            lista.Add(new ENE_MECA
                            {
                                IdCPA = dr.GetInt32(0),
                                Nombre = dr.IsDBNull(1) ? "" : dr.GetString(1),
                                area = dr.IsDBNull(2) ? "" : dr.GetString(2),
                                NombreEmpresa = dr.IsDBNull(3) ? "" : dr.GetString(3),
                                NombreEmpresario = dr.IsDBNull(4) ? "" : dr.GetString(4),
                                PuestoEmpresario = dr.IsDBNull(5) ? "" : dr.GetString(5),
                                grado = dr.IsDBNull(6) ? "" : dr.GetString(6),
                                grupo = dr.IsDBNull(7) ? "" : dr.GetString(7),
                                turno = dr.IsDBNull(8) ? "" : dr.GetString(8),
                                IdUsuario = dr.IsDBNull(9) ? "" : dr.GetString(9),
                                Celular = dr.IsDBNull(10) ? "" : dr.GetString(10),
                                Telefono = dr.IsDBNull(11) ? "" : dr.GetString(11),
                                NSS = dr.IsDBNull(12) ? "" : dr.GetString(12),
                                CURP = dr.IsDBNull(13) ? "" : dr.GetString(13),
                                CorreoElectronico = dr.IsDBNull(14) ? "" : dr.GetString(14),
                                descripcion = dr.IsDBNull(15) ? "" : dr.GetString(15),
                                descripcion2 = dr.IsDBNull(16) ? "" : dr.GetString(16),
                                DirectorNombre = dr.IsDBNull(17) ? "" : dr.GetString(17),
                                DirectorCarrera = dr.IsDBNull(18) ? "" : dr.GetString(18),
                                periodo = dr.IsDBNull(19) ? "" : dr.GetString(19),
                                año = dr.IsDBNull(20) ? "" : dr.GetString(20)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en GetENER_MECA: " + ex.Message);
            }
            // El cierre de conexión es automático gracias al bloque 'using'
            return lista;
        }

        public List<Mecatronica> GetMecatronica()
        {
            List<Mecatronica> lista = new List<Mecatronica>();
            try
            {
                // Usamos la conexión inyectada desde el constructor
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SPP_Mecatronica", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    connection.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            // Llenado directo con validación de nulos por cada columna
                            lista.Add(new Mecatronica
                            {
                                IdCPA = dr.GetInt32(0),
                                Nombre = dr.IsDBNull(1) ? "" : dr.GetString(1),
                                area = dr.IsDBNull(2) ? "" : dr.GetString(2),
                                NombreEmpresa = dr.IsDBNull(3) ? "" : dr.GetString(3),
                                NombreEmpresario = dr.IsDBNull(4) ? "" : dr.GetString(4),
                                PuestoEmpresario = dr.IsDBNull(5) ? "" : dr.GetString(5),
                                grado = dr.IsDBNull(6) ? "" : dr.GetString(6),
                                grupo = dr.IsDBNull(7) ? "" : dr.GetString(7),
                                turno = dr.IsDBNull(8) ? "" : dr.GetString(8),
                                IdUsuario = dr.IsDBNull(9) ? "" : dr.GetString(9),
                                Celular = dr.IsDBNull(10) ? "" : dr.GetString(10),
                                Telefono = dr.IsDBNull(11) ? "" : dr.GetString(11),
                                NSS = dr.IsDBNull(12) ? "" : dr.GetString(12),
                                CURP = dr.IsDBNull(13) ? "" : dr.GetString(13),
                                CorreoElectronico = dr.IsDBNull(14) ? "" : dr.GetString(14),
                                descripcion = dr.IsDBNull(15) ? "" : dr.GetString(15),
                                descripcion2 = dr.IsDBNull(16) ? "" : dr.GetString(16),
                                DirectorNombre = dr.IsDBNull(17) ? "" : dr.GetString(17),
                                DirectorCarrera = dr.IsDBNull(18) ? "" : dr.GetString(18),
                                periodo = dr.IsDBNull(19) ? "" : dr.GetString(19),
                                año = dr.IsDBNull(20) ? "" : dr.GetString(20)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en GetMecatronica: " + ex.Message);
                // Devolvemos la lista vacía para no romper la vista
            }
            return lista;
        }

        public List<MAN> GetMAN()
        {
            List<MAN> lista = new List<MAN>();
            try
            {
                // Usamos la conexión inyectada
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SPP_MAN", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    connection.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            // Llenado directo con validación de nulos
                            lista.Add(new MAN
                            {
                                IdCPA = dr.GetInt32(0),
                                Nombre = dr.IsDBNull(1) ? "" : dr.GetString(1),
                                area = dr.IsDBNull(2) ? "" : dr.GetString(2),
                                NombreEmpresa = dr.IsDBNull(3) ? "" : dr.GetString(3),
                                NombreEmpresario = dr.IsDBNull(4) ? "" : dr.GetString(4),
                                PuestoEmpresario = dr.IsDBNull(5) ? "" : dr.GetString(5),
                                grado = dr.IsDBNull(6) ? "" : dr.GetString(6),
                                grupo = dr.IsDBNull(7) ? "" : dr.GetString(7),
                                turno = dr.IsDBNull(8) ? "" : dr.GetString(8),
                                IdUsuario = dr.IsDBNull(9) ? "" : dr.GetString(9),
                                Celular = dr.IsDBNull(10) ? "" : dr.GetString(10),
                                Telefono = dr.IsDBNull(11) ? "" : dr.GetString(11),
                                NSS = dr.IsDBNull(12) ? "" : dr.GetString(12),
                                CURP = dr.IsDBNull(13) ? "" : dr.GetString(13),
                                CorreoElectronico = dr.IsDBNull(14) ? "" : dr.GetString(14),
                                descripcion = dr.IsDBNull(15) ? "" : dr.GetString(15),
                                descripcion2 = dr.IsDBNull(16) ? "" : dr.GetString(16),
                                DirectorNombre = dr.IsDBNull(17) ? "" : dr.GetString(17),
                                DirectorCarrera = dr.IsDBNull(18) ? "" : dr.GetString(18),
                                periodo = dr.IsDBNull(19) ? "" : dr.GetString(19),
                                año = dr.IsDBNull(20) ? "" : dr.GetString(20)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en GetMAN: " + ex.Message);
            }
            return lista;
        }

        public List<PRO> GetPRO()
        {
            List<PRO> lista = new List<PRO>();
            try
            {
                // Usamos la conexión gestionada por el constructor para estadias_model_db
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SPP_PRO", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    connection.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            // Llenado directo con validación de nulos por cada columna
                            lista.Add(new PRO
                            {
                                IdCPA = dr.GetInt32(0),
                                Nombre = dr.IsDBNull(1) ? "" : dr.GetString(1),
                                area = dr.IsDBNull(2) ? "" : dr.GetString(2),
                                NombreEmpresa = dr.IsDBNull(3) ? "" : dr.GetString(3),
                                NombreEmpresario = dr.IsDBNull(4) ? "" : dr.GetString(4),
                                PuestoEmpresario = dr.IsDBNull(5) ? "" : dr.GetString(5),
                                grado = dr.IsDBNull(6) ? "" : dr.GetString(6),
                                grupo = dr.IsDBNull(7) ? "" : dr.GetString(7),
                                turno = dr.IsDBNull(8) ? "" : dr.GetString(8),
                                IdUsuario = dr.IsDBNull(9) ? "" : dr.GetString(9),
                                Celular = dr.IsDBNull(10) ? "" : dr.GetString(10),
                                Telefono = dr.IsDBNull(11) ? "" : dr.GetString(11),
                                NSS = dr.IsDBNull(12) ? "" : dr.GetString(12),
                                CURP = dr.IsDBNull(13) ? "" : dr.GetString(13),
                                CorreoElectronico = dr.IsDBNull(14) ? "" : dr.GetString(14),
                                descripcion = dr.IsDBNull(15) ? "" : dr.GetString(15),
                                descripcion2 = dr.IsDBNull(16) ? "" : dr.GetString(16),
                                DirectorNombre = dr.IsDBNull(17) ? "" : dr.GetString(17),
                                DirectorCarrera = dr.IsDBNull(18) ? "" : dr.GetString(18),
                                periodo = dr.IsDBNull(19) ? "" : dr.GetString(19),
                                año = dr.IsDBNull(20) ? "" : dr.GetString(20)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en GetPRO: " + ex.Message);
                // Devolvemos la lista vacía para no romper la interfaz de usuario
            }
            return lista;
        }

        public List<CPA> GetCPA()
        {
            List<CPA> lista = new List<CPA>();
            try
            {
                // Usamos la conexión inyectada para estadias_model_db
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_GetCPA", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    connection.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            // Inicialización directa para optimizar memoria
                            lista.Add(new CPA
                            {
                                IdCPA = dr.GetInt32(0),
                                Nombre = dr.IsDBNull(1) ? "" : dr.GetString(1),
                                IdArea = dr.IsDBNull(2) ? 0 : dr.GetInt32(2),
                                NombreEmpresa = dr.IsDBNull(3) ? "" : dr.GetString(3),
                                NombreEmpresario = dr.IsDBNull(4) ? "" : dr.GetString(4),
                                PuestoEmpresario = dr.IsDBNull(5) ? "" : dr.GetString(5),
                                IdGrado = dr.IsDBNull(6) ? 0 : dr.GetInt32(6),
                                IdGrupo = dr.IsDBNull(7) ? 0 : dr.GetInt32(7),
                                IdTurno = dr.IsDBNull(8) ? 0 : dr.GetInt32(8),
                                IdUsuario = dr.IsDBNull(9) ? "" : dr.GetString(9),
                                Celular = dr.IsDBNull(10) ? "" : dr.GetString(10),
                                Telefono = dr.IsDBNull(11) ? "" : dr.GetString(11),
                                NSS = dr.IsDBNull(12) ? "" : dr.GetString(12),
                                CURP = dr.IsDBNull(13) ? "" : dr.GetString(13),
                                CorreoElectronico = dr.IsDBNull(14) ? "" : dr.GetString(14),
                                IdPeriodo = dr.IsDBNull(15) ? 0 : dr.GetInt32(15),
                                IdAño = dr.IsDBNull(16) ? 0 : dr.GetInt32(16)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en GetCPA: " + ex.Message);
            }
            // El 'using' se encarga de cerrar la conexión, ya no dependemos del finally
            return lista;
        }

        public List<CPA> GetHistCPA(int ida, int idp)
        {
            List<CPA> lista = new List<CPA>();
            try
            {
                // Usamos la conexión inyectada para estadias_model_db
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_GetHistCPA", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ida", ida);
                    cmd.Parameters.AddWithValue("@idp", idp);

                    connection.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new CPA
                            {
                                IdCPA = dr.GetInt32(0),
                                Nombre = dr.IsDBNull(1) ? "" : dr.GetString(1),
                                IdArea = dr.IsDBNull(2) ? 0 : dr.GetInt32(2),
                                NombreEmpresa = dr.IsDBNull(3) ? "" : dr.GetString(3),
                                NombreEmpresario = dr.IsDBNull(4) ? "" : dr.GetString(4),
                                PuestoEmpresario = dr.IsDBNull(5) ? "" : dr.GetString(5),
                                IdGrado = dr.IsDBNull(6) ? 0 : dr.GetInt32(6),
                                IdGrupo = dr.IsDBNull(7) ? 0 : dr.GetInt32(7),
                                IdTurno = dr.IsDBNull(8) ? 0 : dr.GetInt32(8),
                                IdUsuario = dr.IsDBNull(9) ? "" : dr.GetString(9),
                                Celular = dr.IsDBNull(10) ? "" : dr.GetString(10),
                                Telefono = dr.IsDBNull(11) ? "" : dr.GetString(11),
                                NSS = dr.IsDBNull(12) ? "" : dr.GetString(12),
                                CURP = dr.IsDBNull(13) ? "" : dr.GetString(13),
                                CorreoElectronico = dr.IsDBNull(14) ? "" : dr.GetString(14),
                                IdPeriodo = dr.IsDBNull(15) ? 0 : dr.GetInt32(15),
                                IdAño = dr.IsDBNull(16) ? 0 : dr.GetInt32(16)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en GetHistCPA: " + ex.Message);
            }

            return lista;
        }
        //public List<CPA> GetCPA(int Area)
        //{
        //    List<CPA> lista = new List<CPA>();
        //    try
        //    {
        //        string sql = "SP_GetCPA @idarea = " + Area;
        //        SqlCommand cmd = new SqlCommand(sql, conn);
        //        conn.Open();
        //        SqlDataReader dr = cmd.ExecuteReader();
        //        CPA cpa;
        //        while (dr.Read())
        //        {
        //            cpa = new CPA();
        //            cpa.IdCPA = dr.GetInt32(0);
        //            cpa.Nombre = dr.GetString(1);
        //            cpa.IdArea = dr.GetInt32(2);
        //            cpa.NombreEmpresa = dr.GetString(3);
        //            cpa.NombreEmpresario = dr.GetString(4);
        //            cpa.PuestoEmpresario = dr.GetString(5);
        //            cpa.IdGrado = dr.GetInt32(6);
        //            cpa.IdGrupo = dr.GetInt32(7);
        //            cpa.IdTurno = dr.GetInt32(8);
        //            cpa.IdUsuario = dr.GetString(9);
        //            cpa.Celular = dr.GetString(10);
        //            cpa.Telefono = dr.GetString(11);
        //            cpa.NSS = dr.GetString(12);
        //            cpa.CURP = dr.GetString(13);
        //            cpa.CorreoElectronico = dr.GetString(14);
        //            lista.Add(cpa);
        //            cpa = null;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        lista = new List<CPA>();
        //    }
        //    finally
        //    {
        //        conn.Close();
        //    }
        //    return lista;
        //}

        public int SetPerfil(Perfil perfil)
        {
            int res = 0;
            try
            {
                // Usamos la conexión gestionada por el constructor para estadias_model_db
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_SetPerfil", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Pasamos los parámetros de forma segura
                    cmd.Parameters.AddWithValue("@idp", perfil.IdPerfil);
                    cmd.Parameters.AddWithValue("@nombre", perfil.perfil ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@des", perfil.Descripcion ?? (object)DBNull.Value);

                    connection.Open();
                    cmd.ExecuteNonQuery();

                    // Si llegamos aquí sin excepciones, la operación fue exitosa
                    res = 1;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en SetPerfil: " + ex.Message);
                res = 0;
            }
            // El 'using' se encarga de cerrar la conexión automáticamente

            return res;
        }
        public List<Perfil> GetPerfiles()
        {
            List<Perfil> lista = new List<Perfil>();
            try
            {
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_GetPerfil", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    connection.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Perfil
                            {
                                IdPerfil = dr.GetInt32(0),
                                perfil = dr.IsDBNull(1) ? "" : dr.GetString(1),
                                Descripcion = dr.IsDBNull(2) ? "" : dr.GetString(2)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en GetPerfiles: " + ex.Message);
            }
            return lista;
        }
        public int SetGrados(Grado grado, int opcion)
        {
            int res = 0;
            try
            {
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_SetGrado", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idgrado", grado.IdGrado);
                    cmd.Parameters.AddWithValue("@grado", grado.grado ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@op", opcion);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                    res = 1;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en SetGrados: " + ex.Message);
                res = 0;
            }
            return res;
        }

        public List<Grado> GetGrados()
        {
            List<Grado> lista = new List<Grado>();
            try
            {
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_GetGrado", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    connection.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Grado
                            {
                                IdGrado = dr.GetInt32(0),
                                grado = dr.IsDBNull(1) ? "" : dr.GetString(1)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en GetGrados: " + ex.Message);
            }
            return lista;
        }
        public int SetGrupos(Grupo grupo, int opcion)
        {
            int res = 0;
            try
            {
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_SetGrupo", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idg", grupo.IdGrupo);
                    cmd.Parameters.AddWithValue("@nombre", grupo.grupo ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@op", opcion);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                    res = 1;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en SetGrupos: " + ex.Message);
                res = 0;
            }
            return res;
        }

        public List<Grupo> GetGrupos()
        {
            List<Grupo> lista = new List<Grupo>();
            try
            {
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_GetGrupo", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    connection.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Grupo
                            {
                                IdGrupo = dr.GetInt32(0),
                                grupo = dr.IsDBNull(1) ? "" : dr.GetString(1)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en GetGrupos: " + ex.Message);
            }
            return lista;
        }

        public int SetTurnos(Turno turno, int opcion)
        {
            int res = 0;
            try
            {
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_SetTurno", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idt", turno.IdTurno);
                    cmd.Parameters.AddWithValue("@turno", turno.turno ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@op", opcion);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                    res = 1;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en SetTurnos: " + ex.Message);
                res = 0;
            }
            return res;
        }

        public List<Turno> GetTurnos()
        {
            List<Turno> lista = new List<Turno>();
            try
            {
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_GetTurno", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    connection.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Turno
                            {
                                IdTurno = dr.GetInt32(0),
                                turno = dr.IsDBNull(1) ? "" : dr.GetString(1)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en GetTurnos: " + ex.Message);
            }
            return lista;
        }

        public int SetAreas(Area area, int opcion)
        {
            int res = 0;
            try
            {
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_SetArea", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Pasamos los parámetros de forma segura y corregida
                    cmd.Parameters.AddWithValue("@nombre", area.nombre ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@descripcion", area.Descripcion ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@descripcion2", area.Descripcion2 ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@director", area.Director ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@directorCarrera", area.DirectorCarrera ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@op", opcion);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                    res = 1;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en SetAreas: " + ex.Message);
                res = 0;
            }
            return res;
        }

        public List<Area> GetAreas()
        {
            List<Area> lista = new List<Area>();
            try
            {
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_GetArea", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    connection.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Area
                            {
                                IdArea = dr.GetInt32(0),
                                nombre = dr.IsDBNull(1) ? "" : dr.GetString(1),
                                Descripcion = dr.IsDBNull(2) ? "" : dr.GetString(2),
                                Descripcion2 = dr.IsDBNull(3) ? "" : dr.GetString(3),
                                Director = dr.IsDBNull(4) ? "" : dr.GetString(4),
                                DirectorCarrera = dr.IsDBNull(5) ? "" : dr.GetString(5),
                                Carrera = dr.IsDBNull(6) ? "" : dr.GetString(6)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en GetAreas: " + ex.Message);
            }
            return lista;
        }
        public int SetPeriodo(Periodos periodo, int opcion)
        {
            int res = 0;
            try
            {
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_SetPeriodo", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idp", periodo.IdPeriodo);
                    cmd.Parameters.AddWithValue("@periodo", periodo.Periodo ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@op", opcion);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                    res = 1;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en SetPeriodo: " + ex.Message);
                res = 0;
            }
            return res;
        }

        public List<Periodos> GetPeriodo()
        {
            List<Periodos> lista = new List<Periodos>();
            try
            {
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_GetPeriodo", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    connection.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Periodos
                            {
                                IdPeriodo = dr.GetInt32(0),
                                Periodo = dr.IsDBNull(1) ? "" : dr.GetString(1)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en GetPeriodo: " + ex.Message);
            }
            return lista;
        }

        public int SetAño(Años año, int opcion)
        {
            int res = 0;
            try
            {
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_SetAño", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idaño", año.IdAño);
                    cmd.Parameters.AddWithValue("@año", año.Año ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@op", opcion);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                    res = 1;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en SetAño: " + ex.Message);
                res = 0;
            }
            return res;
        }

        public List<Años> GetAño()
        {
            List<Años> lista = new List<Años>();
            try
            {
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_GetAño", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    connection.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Años
                            {
                                IdAño = dr.GetInt32(0),
                                Año = dr.IsDBNull(1) ? "" : dr.GetString(1)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en GetAño: " + ex.Message);
            }
            return lista;
        }

        public int SetUsuarios(Usuario usuario, int opcion)
        {
            int res = 0;
            try
            {
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_SetUsuario", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Mapeo de parámetros con protección contra nulos
                    cmd.Parameters.AddWithValue("@idu", usuario.IdUsuario);
                    cmd.Parameters.AddWithValue("@idp", usuario.IdPerfil);
                    cmd.Parameters.AddWithValue("@nombre", usuario.Nombre ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@paterno", usuario.Paterno ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@materno", usuario.Materno ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@username", usuario.Username ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@contra", usuario.Contraseña ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@correo", usuario.CorreoElectronico ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@ida", usuario.IdArea);
                    cmd.Parameters.AddWithValue("@microsoftIdentifier", (object)usuario.MicrosoftIdentifier ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@op", opcion);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                    res = 1;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en SetUsuarios: " + ex.Message);
                res = 0;
            }
            return res;
        }

        public bool DeshabilitarUsuarioPorAsesor(string correo, int idPerfil, int idArea)
        {
            try
            {
                // Buscamos al usuario usando el método que ya modernizamos anteriormente
                var usuario = GetAllUsuarios().FirstOrDefault(u =>
                    !string.IsNullOrEmpty(u.CorreoElectronico) &&
                    u.CorreoElectronico.Trim().Equals(correo.Trim(), StringComparison.OrdinalIgnoreCase) &&
                    u.IdPerfil == idPerfil &&
                    u.IdArea == idArea
                );

                if (usuario == null) return false;

                string sql = "UPDATE Usuario1 SET Estado = 0 WHERE IdUsuario = @idUsuario";

                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@idUsuario", usuario.IdUsuario);
                    connection.Open();
                    int filasAfectadas = cmd.ExecuteNonQuery();
                    return filasAfectadas > 0;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en DeshabilitarUsuario: " + ex.Message);
                return false;
            }
        }
        public int SetCPA2(CPA cpa, int opcion)
        {
            int res = 0;
            try
            {
                // NOTA: Ya no usamos System.Web.HttpContext.Current.Session.
                // Los valores de sesión se gestionan ahora en el Controller y se pasan al modelo.

                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_SetCPA", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Mapeo de parámetros con protección contra nulos (?? DBNull.Value)
                    cmd.Parameters.AddWithValue("@idcpa", cpa.IdCPA);
                    cmd.Parameters.AddWithValue("@nombre", cpa.Nombre ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@idarea", cpa.IdArea);
                    cmd.Parameters.AddWithValue("@nombreempresa", cpa.NombreEmpresa ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@nombreempresario", cpa.NombreEmpresario ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@puestoempresario", cpa.PuestoEmpresario ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@idgrado", cpa.IdGrado);
                    cmd.Parameters.AddWithValue("@idgrupo", cpa.IdGrupo);
                    cmd.Parameters.AddWithValue("@idturno", cpa.IdTurno);
                    cmd.Parameters.AddWithValue("@idusuario", cpa.IdUsuario ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@celular", cpa.Celular ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@telefono", cpa.Telefono ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@nss", cpa.NSS ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@curp", cpa.CURP ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@correoelectronico", cpa.CorreoElectronico ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@periodo", cpa.IdPeriodo);
                    cmd.Parameters.AddWithValue("@año", cpa.IdAño);
                    cmd.Parameters.AddWithValue("@op", opcion);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                    res = 1;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en SetCPA2: " + ex.Message);
                res = 0;
            }
            // El 'using' cierra la conexión automáticamente.

            return res;
        }

        public List<Usuario> GetUsuarios2(string matricula)
        {
            List<Usuario> lista = new List<Usuario>();
            try
            {
                // Usamos la conexión inyectada desde el constructor
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_GetUsuario2", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Pasamos la matrícula que ahora recibimos como parámetro del Controller
                    cmd.Parameters.AddWithValue("@idusuario", (object)matricula ?? DBNull.Value);

                    connection.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Usuario
                            {
                                IdUsuario = dr.GetInt32(0),
                                IdPerfil = dr.GetInt32(1),
                                Nombre = dr.IsDBNull(2) ? "" : dr.GetString(2),
                                Paterno = dr.IsDBNull(3) ? "" : dr.GetString(3),
                                Materno = dr.IsDBNull(4) ? "" : dr.GetString(4),
                                Username = dr.IsDBNull(5) ? "" : dr.GetString(5),
                                // El índice 6 parece saltarse en tu original, mantenemos el 7 para Correo
                                CorreoElectronico = dr.IsDBNull(7) ? "" : dr.GetString(7)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en GetUsuarios2: " + ex.Message);
            }

            return lista;
        }

        public List<Usuario> GetUsuarios()
        {
            List<Usuario> lista = new List<Usuario>();
            try
            {
                // Usamos GetConnection() inyectada para estadias_model_db
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_GetUsuario", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    connection.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Usuario
                            {
                                IdUsuario = dr.GetInt32(0),
                                IdPerfil = dr.GetInt32(1),
                                Nombre = dr.IsDBNull(2) ? "" : dr.GetString(2),
                                Paterno = dr.IsDBNull(3) ? "" : dr.GetString(3),
                                Materno = dr.IsDBNull(4) ? "" : dr.GetString(4),
                                Username = dr.IsDBNull(5) ? "" : dr.GetString(5),
                                Contraseña = dr.IsDBNull(6) ? "" : dr.GetString(6),
                                CorreoElectronico = dr.IsDBNull(7) ? "" : dr.GetString(7),
                                IdArea = dr.IsDBNull(8) ? 0 : dr.GetInt32(8),
                                // El índice 10 es el MicrosoftIdentifier (importante para el login institucional)
                                MicrosoftIdentifier = dr.IsDBNull(10) ? null : dr.GetString(10)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en GetUsuarios: " + ex.Message);
            }

            return lista;
        }

        public List<Usuario> GetUsuarios3(string correoSession)
        {
            List<Usuario> lista = new List<Usuario>();
            try
            {
                // Usamos la conexión inyectada desde el constructor para estadias_model_db
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_GetUsuario3", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // El valor de sesión ahora viene como parámetro del Controller
                    cmd.Parameters.AddWithValue("@correoelectronico", (object)correoSession ?? DBNull.Value);

                    connection.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Usuario
                            {
                                // Basado en tu SP original que solo devolvía el correo en la posición 0
                                CorreoElectronico = dr.IsDBNull(0) ? "" : dr.GetString(0)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en GetUsuarios3: " + ex.Message);
            }

            return lista;
        }

        /////////////// SEGUIMIENTO ACADEMICO /////////////////

        public int SetCPAEtapa(int idCPA, int etapa)
        {
            int res = 0;
            try
            {
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SetCPAEtapa", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idcpa", idCPA);
                    cmd.Parameters.AddWithValue("@etapa", etapa);

                    connection.Open();
                    // Usamos ExecuteScalar para capturar el ID o resultado del SP
                    var result = cmd.ExecuteScalar();
                    res = result != null ? Convert.ToInt32(result) : 0;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en SetCPAEtapa: " + ex.Message);
                res = 0;
            }
            return res;
        }
        public List<IndexValidacion> GetIndexValidacion()
        {
            List<IndexValidacion> lista = new List<IndexValidacion>();
            try
            {
                // Usamos GetConnection() inyectada desde el constructor
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("GetAvancesCPA", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    connection.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            // Inicialización directa para optimizar el rendimiento
                            lista.Add(new IndexValidacion
                            {
                                Id = dr.GetInt32(0),
                                Nombre = dr.IsDBNull(1) ? "" : dr.GetString(1),
                                Matricula = dr.IsDBNull(2) ? "" : dr.GetString(2),
                                Area = dr.IsDBNull(3) ? "" : dr.GetString(3),
                                Grado = dr.IsDBNull(4) ? "" : dr.GetString(4),
                                Grupo = dr.IsDBNull(5) ? "" : dr.GetString(5),
                                Turno = dr.IsDBNull(6) ? "" : dr.GetString(6),
                                Proyecto = dr.IsDBNull(7) ? "" : dr.GetString(7)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Esto te ayuda a ver errores de SQL en la consola de depuración de VS
                Debug.WriteLine("Error en GetIndexValidacion: " + ex.Message);
            }

            return lista;
        }
        public List<IndexValidacion> GetIndexValidacion(int Area)
        {
            List<IndexValidacion> lista = new List<IndexValidacion>();
            try
            {
                // Usamos GetConnection() inyectada
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("GetAvancesCPA", connection))
                {
                    // CAMBIO IMPORTANTE: Definir que es un Stored Procedure y usar Parameters
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idarea", Area);

                    connection.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new IndexValidacion
                            {
                                Id = dr.GetInt32(0),
                                Nombre = dr.IsDBNull(1) ? "" : dr.GetString(1),
                                Matricula = dr.IsDBNull(2) ? "" : dr.GetString(2),
                                Area = dr.IsDBNull(3) ? "" : dr.GetString(3),
                                Grado = dr.IsDBNull(4) ? "" : dr.GetString(4),
                                Grupo = dr.IsDBNull(5) ? "" : dr.GetString(5),
                                Turno = dr.IsDBNull(6) ? "" : dr.GetString(6),
                                Proyecto = dr.IsDBNull(7) ? "" : dr.GetString(7)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error en GetIndexValidacion por Area ({Area}): {ex.Message}");
            }

            return lista;
        }

        public List<IndexValidacion> GetHistIndexValidacion(int Area, int ida, int idp)
        {
            List<IndexValidacion> lista = new List<IndexValidacion>();
            try
            {
                // Usamos GetConnection() inyectada para estadias_model_db
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("GetHistAvancesCPA", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Parámetros seguros para filtrar por Área, Año y Periodo
                    cmd.Parameters.AddWithValue("@idarea", Area);
                    cmd.Parameters.AddWithValue("@ida", ida);
                    cmd.Parameters.AddWithValue("@idp", idp);

                    connection.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new IndexValidacion
                            {
                                Id = dr.GetInt32(0),
                                Nombre = dr.IsDBNull(1) ? "" : dr.GetString(1),
                                Matricula = dr.IsDBNull(2) ? "" : dr.GetString(2),
                                Area = dr.IsDBNull(3) ? "" : dr.GetString(3),
                                Grado = dr.IsDBNull(4) ? "" : dr.GetString(4),
                                Grupo = dr.IsDBNull(5) ? "" : dr.GetString(5),
                                Turno = dr.IsDBNull(6) ? "" : dr.GetString(6),
                                Proyecto = dr.IsDBNull(7) ? "" : dr.GetString(7)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en GetHistIndexValidacion: " + ex.Message);
            }

            return lista;
        }

        public int SetAsesor(Asesor usu, int opcion)
        {
            int res = 0;
            try
            {
                // Usamos GetConnection() inyectada desde el constructor
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SetAsesor", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Mapeo seguro con protección contra nulos para evitar que la BD de la escuela truene
                    cmd.Parameters.AddWithValue("@idu", usu.IdAsesor);
                    cmd.Parameters.AddWithValue("@nombre", usu.Nombre ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@paterno", usu.Paterno ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@materno", usu.Materno ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@username", usu.Username ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@contra", usu.Password1 ?? (object)DBNull.Value);
                    // Corregimos la falta de '@' en el parámetro original
                    cmd.Parameters.AddWithValue("@correo", usu.CorreoElectronico ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@microsoftIdentifier", (object)usu.MicrosoftIdentifier ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@tel", usu.Telefono ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@ida", usu.IdArea);
                    cmd.Parameters.AddWithValue("@op", opcion);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                    res = 1;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en SetAsesor: " + ex.Message);
                res = 0;
            }
            return res;
        }


        public List<Asesor> GetAsesor()
        {
            List<Asesor> lista = new List<Asesor>();
            try
            {
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("GetAsesor", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    connection.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Asesor
                            {
                                IdAsesor = dr.GetInt32(0),
                                Nombre = dr.IsDBNull(1) ? "" : dr.GetString(1),
                                CorreoElectronico = dr.IsDBNull(2) ? "" : dr.GetString(2),
                                Telefono = dr.IsDBNull(3) ? "" : dr.GetString(3),
                                Username = dr.IsDBNull(4) ? "" : dr.GetString(4),
                                Password1 = dr.IsDBNull(5) ? "" : dr.GetString(5),
                                IdArea = dr.IsDBNull(6) ? 0 : dr.GetInt32(6),
                                Paterno = dr.IsDBNull(7) ? "" : dr.GetString(7),
                                Materno = dr.IsDBNull(8) ? "" : dr.GetString(8)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en GetAsesor: " + ex.Message);
            }
            return lista;
        }


        public List<Asesor> GetAsesor(int Area)
        {
            List<Asesor> lista = new List<Asesor>();
            try
            {
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("GetAsesor", connection))
                {
                    // CAMBIO CLAVE: Usar CommandType y Parameters en lugar de concatenar el string SQL
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idarea", Area);

                    connection.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Asesor
                            {
                                IdAsesor = dr.GetInt32(0),
                                Nombre = dr.IsDBNull(1) ? "" : dr.GetString(1),
                                CorreoElectronico = dr.IsDBNull(2) ? "" : dr.GetString(2),
                                Telefono = dr.IsDBNull(3) ? "" : dr.GetString(3),
                                Username = dr.IsDBNull(4) ? "" : dr.GetString(4),
                                Password1 = dr.IsDBNull(5) ? "" : dr.GetString(5),
                                IdArea = dr.IsDBNull(6) ? 0 : dr.GetInt32(6),
                                Paterno = dr.IsDBNull(7) ? "" : dr.GetString(7),
                                Materno = dr.IsDBNull(8) ? "" : dr.GetString(8)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error en GetAsesor por Área ({Area}): {ex.Message}");
            }
            return lista;
        }

        public int SetSeguimiento1(Seguimiento seg, int opcion)
        {
            // NOTA: La variable de sesión 'Mat' ahora debe ser asignada al objeto 'seg' 
            // en el Controller antes de llamar a este método.
            int res = 0;
            try
            {
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SetSeguimiento1", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Mapeo seguro con protección contra nulos para evitar errores en el SP
                    cmd.Parameters.AddWithValue("@id", seg.IdSeguimiento);
                    cmd.Parameters.AddWithValue("@ase", seg.IdAsesor);
                    cmd.Parameters.AddWithValue("@corr", seg.CorreoElectronicoAsesor ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@tela", seg.TelefonoAsesor ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@asee", seg.AsesorEmpresarial ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@corre", seg.CorreoElectronicoEmpresario ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@tele", seg.TelefonoEmpresario ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@pro", seg.Proyecto ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@obj", seg.Objetivo ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@des", seg.Descripcion ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@fec", seg.FechaRegistro);
                    cmd.Parameters.AddWithValue("@idusuario", seg.IdUsuario ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@nombre", seg.Nombre ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@op", opcion);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                    res = 1;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en SetSeguimiento1: " + ex.Message);
                res = 0;
            }
            return res;
        }

        public List<Seguimiento> GetSeguimiento()
        {
            List<Seguimiento> lista = new List<Seguimiento>();
            try
            {
                // Usamos la conexión inyectada desde el constructor
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("GetSeguimiento", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    connection.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Seguimiento
                            {
                                IdSeguimiento = dr.GetInt32(0),
                                IdAsesor = dr.IsDBNull(1) ? 0 : dr.GetInt32(1),
                                CorreoElectronicoAsesor = dr.IsDBNull(2) ? "" : dr.GetString(2),
                                TelefonoAsesor = dr.IsDBNull(3) ? "" : dr.GetString(3),
                                AsesorEmpresarial = dr.IsDBNull(4) ? "" : dr.GetString(4),
                                CorreoElectronicoEmpresario = dr.IsDBNull(5) ? "" : dr.GetString(5),
                                TelefonoEmpresario = dr.IsDBNull(6) ? "" : dr.GetString(6),
                                Proyecto = dr.IsDBNull(7) ? "" : dr.GetString(7),
                                Objetivo = dr.IsDBNull(8) ? "" : dr.GetString(8),
                                Descripcion = dr.IsDBNull(9) ? "" : dr.GetString(9),
                                FechaRegistro = dr.IsDBNull(10) ? DateTime.MinValue : dr.GetDateTime(10),
                                IdUsuario = dr.IsDBNull(11) ? "" : dr.GetString(11),
                                Nombre = dr.IsDBNull(12) ? "" : dr.GetString(12)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en GetSeguimiento: " + ex.Message);
            }
            return lista;
        }

        public List<Seguimiento> GetSeguimiento(int Area)
        {
            List<Seguimiento> lista = new List<Seguimiento>();
            try
            {
                // Usamos GetConnection() inyectada desde el constructor
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("GetSeguimiento", connection))
                {
                    // Definimos que es un Stored Procedure y pasamos el parámetro correctamente
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idarea", Area);

                    connection.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Seguimiento
                            {
                                IdSeguimiento = dr.GetInt32(0),
                                IdAsesor = dr.IsDBNull(1) ? 0 : dr.GetInt32(1),
                                CorreoElectronicoAsesor = dr.IsDBNull(2) ? "" : dr.GetString(2),
                                TelefonoAsesor = dr.IsDBNull(3) ? "" : dr.GetString(3),
                                AsesorEmpresarial = dr.IsDBNull(4) ? "" : dr.GetString(4),
                                CorreoElectronicoEmpresario = dr.IsDBNull(5) ? "" : dr.GetString(5),
                                TelefonoEmpresario = dr.IsDBNull(6) ? "" : dr.GetString(6),
                                Proyecto = dr.IsDBNull(7) ? "" : dr.GetString(7),
                                Objetivo = dr.IsDBNull(8) ? "" : dr.GetString(8),
                                Descripcion = dr.IsDBNull(9) ? "" : dr.GetString(9),
                                FechaRegistro = dr.IsDBNull(10) ? DateTime.MinValue : dr.GetDateTime(10),
                                IdUsuario = dr.IsDBNull(11) ? "" : dr.GetString(11),
                                Nombre = dr.IsDBNull(12) ? "" : dr.GetString(12)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error en GetSeguimiento por Área ({Area}): {ex.Message}");
            }
            return lista;
        }

        public List<Seguimiento> GetHistSeguimiento(int Area, int? ida, int? idp)
        {
            List<Seguimiento> lista = new List<Seguimiento>();
            try
            {
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("GetHistSeguimiento", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Pasamos los parámetros de filtrado (Área, Año y Periodo)
                    cmd.Parameters.AddWithValue("@idarea", Area);
                    cmd.Parameters.AddWithValue("@ida", (object)ida ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@idp", (object)idp ?? DBNull.Value);

                    connection.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Seguimiento
                            {
                                IdSeguimiento = dr.GetInt32(0),
                                IdAsesor = dr.IsDBNull(1) ? 0 : dr.GetInt32(1),
                                CorreoElectronicoAsesor = dr.IsDBNull(2) ? "" : dr.GetString(2),
                                TelefonoAsesor = dr.IsDBNull(3) ? "" : dr.GetString(3),
                                AsesorEmpresarial = dr.IsDBNull(4) ? "" : dr.GetString(4),
                                CorreoElectronicoEmpresario = dr.IsDBNull(5) ? "" : dr.GetString(5),
                                TelefonoEmpresario = dr.IsDBNull(6) ? "" : dr.GetString(6),
                                Proyecto = dr.IsDBNull(7) ? "" : dr.GetString(7),
                                Objetivo = dr.IsDBNull(8) ? "" : dr.GetString(8),
                                Descripcion = dr.IsDBNull(9) ? "" : dr.GetString(9),
                                FechaRegistro = dr.IsDBNull(10) ? DateTime.MinValue : dr.GetDateTime(10),
                                IdUsuario = dr.IsDBNull(11) ? "" : dr.GetString(11),
                                Nombre = dr.IsDBNull(12) ? "" : dr.GetString(12)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en GetHistSeguimiento: " + ex.Message);
            }

            return lista;
        }

        public List<Seguimiento> GetHistSeguimientoTodasLasAreas(int? ida, int? idp)
        {
            var lista = new List<Seguimiento>();

            try
            {
                // Obtenemos las áreas usando el método que ya modernizamos
                var areas = GetAreas();

                if (areas != null && areas.Any())
                {
                    foreach (var area in areas)
                    {
                        // Reutilizamos la lógica de filtrado por área, año y periodo
                        var parciales = GetHistSeguimiento(area.IdArea, ida, idp);

                        if (parciales != null && parciales.Any())
                        {
                            lista.AddRange(parciales);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Registro del error para depuración en Visual Studio
                Debug.WriteLine("Error en GetHistSeguimientoTodasLasAreas: " + ex.Message);
                lista = new List<Seguimiento>();
            }

            return lista;
        }

        public List<Seguimiento> GetSeguimiento2(string idusuario)
        {
            List<Seguimiento> lista = new List<Seguimiento>();
            try
            {
                // Usamos GetConnection() inyectada desde el constructor
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("GetSeguimiento2", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    // Pasamos el ID del usuario (matrícula) como parámetro seguro
                    cmd.Parameters.AddWithValue("@idusuario", idusuario ?? (object)DBNull.Value);

                    connection.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Seguimiento
                            {
                                IdSeguimiento = dr.GetInt32(0),
                                IdAsesor = dr.IsDBNull(1) ? 0 : dr.GetInt32(1),
                                CorreoElectronicoAsesor = dr.IsDBNull(2) ? "" : dr.GetString(2),
                                TelefonoAsesor = dr.IsDBNull(3) ? "" : dr.GetString(3),
                                AsesorEmpresarial = dr.IsDBNull(4) ? "" : dr.GetString(4),
                                CorreoElectronicoEmpresario = dr.IsDBNull(5) ? "" : dr.GetString(5),
                                TelefonoEmpresario = dr.IsDBNull(6) ? "" : dr.GetString(6),
                                Proyecto = dr.IsDBNull(7) ? "" : dr.GetString(7),
                                Objetivo = dr.IsDBNull(8) ? "" : dr.GetString(8),
                                Descripcion = dr.IsDBNull(9) ? "" : dr.GetString(9),
                                FechaRegistro = dr.IsDBNull(10) ? DateTime.MinValue : dr.GetDateTime(10),
                                IdUsuario = dr.IsDBNull(11) ? "" : dr.GetString(11),
                                Nombre = dr.IsDBNull(12) ? "" : dr.GetString(12)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en GetSeguimiento2: " + ex.Message);
            }

            return lista;
        }

        public List<Carrera> GetCarrera()
        {
            List<Carrera> lista = new List<Carrera>();
            try
            {
                // Usamos GetConnection() inyectada desde el constructor
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("GetCarrera", connection))
                {
                    connection.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Carrera
                            {
                                IdArea = dr.GetInt32(0),
                                Area = dr.IsDBNull(1) ? "" : dr.GetString(1)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en GetCarrera: " + ex.Message);
            }
            return lista;
        }

        public List<IndexAsesorAlumno> GetCPAAsesor()
        {
            List<IndexAsesorAlumno> lista = new List<IndexAsesorAlumno>();
            try
            {
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_GetCPAAsesor", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    connection.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new IndexAsesorAlumno
                            {
                                IdIndex = dr.GetInt32(0),
                                Nombre = dr.IsDBNull(1) ? "" : dr.GetString(1),
                                Grado = dr.IsDBNull(2) ? "" : dr.GetString(2),
                                Grupo = dr.IsDBNull(3) ? "" : dr.GetString(3),
                                Turno = dr.IsDBNull(4) ? "" : dr.GetString(4),
                                IdUsuario = dr.IsDBNull(5) ? "" : dr.GetString(5),
                                NombreAsesor = dr.IsDBNull(6) ? "" : dr.GetString(6),
                                Paterno = dr.IsDBNull(7) ? "" : dr.GetString(7),
                                Materno = dr.IsDBNull(8) ? "" : dr.GetString(8)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en GetCPAAsesor: " + ex.Message);
            }
            return lista;
        }

        //public List<IndexAsesorAlumno> GetCPAAsesorIMG()
        //{
        //    List<IndexAsesorAlumno> lista = new List<IndexAsesorAlumno>();
        //    try
        //    {
        //        SqlCommand cmd = new SqlCommand("SP_GetCPAAsesorIMG", conn);
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        conn.Open();
        //        SqlDataReader dr = cmd.ExecuteReader();
        //        IndexAsesorAlumno cpa;
        //        while (dr.Read())
        //        {
        //            cpa = new IndexAsesorAlumno();
        //            cpa.IdIndex = 0; // El SP IMG no devuelve IdIndex, puedes omitir o dejar en 0
        //            cpa.Nombre = dr["Nombre"].ToString();
        //            cpa.Grado = dr["Grado"].ToString();
        //            cpa.Grupo = dr["Grupo"].ToString();
        //            cpa.Turno = dr["Turno"].ToString();
        //            cpa.IdUsuario = dr["Matricula"].ToString();
        //            cpa.NombreAsesor = dr["Nombre"].ToString(); // Nombre del asesor también puede venir aquí
        //            cpa.Paterno = dr["Paterno"].ToString();
        //            cpa.Materno = dr["Materno"].ToString();
        //            cpa.Foto = dr["Foto"] == DBNull.Value ? null : dr["Foto"].ToString();
        //            lista.Add(cpa);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        lista = new List<IndexAsesorAlumno>();
        //    }
        //    finally
        //    {
        //        conn.Close();
        //    }

        //    return lista;
        //}

        public List<IndexAsesorAlumno> GetCPAAsesorIMG(int Area, string idu, string idusuario, int tipo)
        {
            List<IndexAsesorAlumno> lista = new List<IndexAsesorAlumno>();
            try
            {
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_GetCPAAsesorIMG", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idarea", Area);
                    cmd.Parameters.AddWithValue("@idu", idu ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@idusuario", idusuario ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@tipo", tipo);

                    connection.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new IndexAsesorAlumno
                            {
                                IdIndex = 0,
                                Nombre = dr["Nombre"]?.ToString() ?? "",
                                Grado = dr["Grado"]?.ToString() ?? "",
                                Grupo = dr["Grupo"]?.ToString() ?? "",
                                Turno = dr["Turno"]?.ToString() ?? "",
                                IdUsuario = dr["Matricula"]?.ToString() ?? "",
                                NombreAsesor = dr["Nombre"]?.ToString() ?? "",
                                Paterno = dr["Paterno"]?.ToString() ?? "",
                                Materno = dr["Materno"]?.ToString() ?? "",
                                // Manejo seguro de la foto para evitar excepciones
                                Foto = dr["Foto"] == DBNull.Value ? null : dr["Foto"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en GetCPAAsesorIMG: " + ex.Message);
            }
            return lista;
        }


        public List<IndexAsesorAlumno> GetCPAAsesor(int Area, string idu, string idusuario, int tipo)
        {
            List<IndexAsesorAlumno> lista = new List<IndexAsesorAlumno>();
            try
            {
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_GetCPAAsesor", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idarea", Area);
                    cmd.Parameters.AddWithValue("@idu", idu ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@idusuario", idusuario ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@tipo", tipo);

                    connection.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new IndexAsesorAlumno
                            {
                                IdIndex = dr.IsDBNull(0) ? 0 : dr.GetInt32(0),
                                Nombre = dr.IsDBNull(1) ? "" : dr.GetString(1),
                                Grado = dr.IsDBNull(2) ? "" : dr.GetString(2),
                                Grupo = dr.IsDBNull(3) ? "" : dr.GetString(3),
                                Turno = dr.IsDBNull(4) ? "" : dr.GetString(4),
                                IdUsuario = dr.IsDBNull(5) ? "" : dr.GetString(5),
                                NombreAsesor = dr.IsDBNull(6) ? "" : dr.GetString(6),
                                Paterno = dr.IsDBNull(7) ? "" : dr.GetString(7),
                                Materno = dr.IsDBNull(8) ? "" : dr.GetString(8)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en GetCPAAsesor: " + ex.Message);
            }
            return lista;
        }

        public List<IndexAsesorAlumno> GetHistCPAAsesor(int Area, string idu, string idusuario, int tipo, int ida, int idp)
        {
            List<IndexAsesorAlumno> lista = new List<IndexAsesorAlumno>();
            try
            {
                // Usamos GetConnection() inyectada desde el constructor
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_GetHistCPAAsesor", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Parámetros con protección contra nulos para evitar errores de driver
                    cmd.Parameters.AddWithValue("@idarea", Area);
                    cmd.Parameters.AddWithValue("@idu", idu ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@idusuario", idusuario ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@tipo", tipo);
                    cmd.Parameters.AddWithValue("@ida", ida);
                    cmd.Parameters.AddWithValue("@idp", idp);

                    connection.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new IndexAsesorAlumno
                            {
                                IdIndex = dr.IsDBNull(0) ? 0 : dr.GetInt32(0),
                                Nombre = dr.IsDBNull(1) ? "" : dr.GetString(1),
                                Grado = dr.IsDBNull(2) ? "" : dr.GetString(2),
                                Grupo = dr.IsDBNull(3) ? "" : dr.GetString(3),
                                Turno = dr.IsDBNull(4) ? "" : dr.GetString(4),
                                IdUsuario = dr.IsDBNull(5) ? "" : dr.GetString(5),
                                NombreAsesor = dr.IsDBNull(6) ? "" : dr.GetString(6),
                                Paterno = dr.IsDBNull(7) ? "" : dr.GetString(7),
                                Materno = dr.IsDBNull(8) ? "" : dr.GetString(8)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en GetHistCPAAsesor: " + ex.Message);
            }

            return lista;
        }



        public List<IndexAlumno> GetAvanceAlumno(int Username)
        {
            List<IndexAlumno> lista = new List<IndexAlumno>();
            try
            {
                // Usamos GetConnection() inyectada desde el constructor para estadias_model_db
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_GetAvanceAlumno", connection))
                {
                    // CAMBIO IMPORTANTE: Usar CommandType.StoredProcedure y Parameters
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@username", Username);

                    connection.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new IndexAlumno
                            {
                                IdIndex = dr.GetInt32(0),
                                Nombre = dr.IsDBNull(1) ? "" : dr.GetString(1),
                                Grado = dr.IsDBNull(2) ? "" : dr.GetString(2),
                                Grupo = dr.IsDBNull(3) ? "" : dr.GetString(3),
                                Turno = dr.IsDBNull(4) ? "" : dr.GetString(4),
                                IdUsuario = dr.IsDBNull(5) ? "" : dr.GetString(5),
                                NombreAsesor = dr.IsDBNull(6) ? "" : dr.GetString(6),
                                Paterno = dr.IsDBNull(7) ? "" : dr.GetString(7),
                                Materno = dr.IsDBNull(8) ? "" : dr.GetString(8)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en GetAvanceAlumno: " + ex.Message);
            }
            // El bloque 'using' se encarga de cerrar la conexión automáticamente

            return lista;
        }


        public int SetAsesorAlumnoEtapa(int idindex, int etapa)
        {
            int res = 0;
            try
            {
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SetAsesorAlumnoEtapa", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id", idindex);
                    cmd.Parameters.AddWithValue("@etapa", etapa);

                    connection.Open();
                    var result = cmd.ExecuteScalar();
                    res = result != null ? Convert.ToInt32(result) : 0;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en SetAsesorAlumnoEtapa: " + ex.Message);
                res = 0;
            }
            return res;
        }

        public Etapas GetEtapa(int idindex)
        {
            Etapas avance = new Etapas();
            try
            {
                // Eliminamos la concatenación directa para evitar Inyección SQL
                string sql = @"SELECT TOP(1) IdAvance, Etapa1, Etapa1Fecha, Etapa2, Etapa2Fecha, 
                       Etapa3, Etapa3Fecha, Etapa4, Etapa4Fecha, Etapa5, Etapa5Fecha, 
                       Etapa6, Etapa6Fecha, Progreso, IdIndex 
                       FROM Etapas WHERE IdIndex = @idindex";

                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@idindex", idindex);
                    connection.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read()) // Usamos 'if' porque solo esperamos un registro (TOP 1)
                        {
                            avance.IdAvance = dr.GetInt32(0);
                            avance.Etapa1 = dr.GetBoolean(1);
                            avance.Etapa1Fecha = dr.IsDBNull(2) ? DateTime.MinValue : dr.GetDateTime(2);
                            avance.Etapa2 = dr.GetBoolean(3);
                            avance.Etapa2Fecha = dr.IsDBNull(4) ? DateTime.MinValue : dr.GetDateTime(4);
                            avance.Etapa3 = dr.GetBoolean(5);
                            avance.Etapa3Fecha = dr.IsDBNull(6) ? DateTime.MinValue : dr.GetDateTime(6);
                            avance.Etapa4 = dr.GetBoolean(7);
                            avance.Etapa4Fecha = dr.IsDBNull(8) ? DateTime.MinValue : dr.GetDateTime(8);
                            avance.Etapa5 = dr.GetBoolean(9);
                            avance.Etapa5Fecha = dr.IsDBNull(10) ? DateTime.MinValue : dr.GetDateTime(10);
                            avance.Etapa6 = dr.GetBoolean(11);
                            avance.Etapa6Fecha = dr.IsDBNull(12) ? DateTime.MinValue : dr.GetDateTime(12);
                            avance.Progreso = dr.IsDBNull(13) ? 0 : dr.GetInt32(13);
                            avance.IdIndex = dr.IsDBNull(14) ? 0 : dr.GetInt32(14);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en GetEtapa: " + ex.Message);
                avance = new Etapas();
            }
            return avance;
        }

        public List<DetallesAsesor> GetDetallesAsesor()
        {
            List<DetallesAsesor> lista = new List<DetallesAsesor>();
            try
            {
                // Usamos GetConnection() inyectada desde el constructor para estadias_model_db
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_DetallesAsesor", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    connection.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            // Inicialización directa para optimizar el rendimiento de la memoria
                            lista.Add(new DetallesAsesor
                            {
                                Id = dr.GetInt32(0),
                                Nombre = dr.IsDBNull(1) ? "" : dr.GetString(1),
                                Area = dr.IsDBNull(2) ? "" : dr.GetString(2),
                                Grado = dr.IsDBNull(3) ? "" : dr.GetString(3),
                                Grupo = dr.IsDBNull(4) ? "" : dr.GetString(4),
                                Turno = dr.IsDBNull(5) ? "" : dr.GetString(5),
                                IdUsuario = dr.IsDBNull(6) ? "" : dr.GetString(6),
                                NombreAsesor = dr.IsDBNull(7) ? "" : dr.GetString(7),
                                Objetivo = dr.IsDBNull(8) ? "" : dr.GetString(8),
                                Descripcion = dr.IsDBNull(9) ? "" : dr.GetString(9),
                                Proyecto = dr.IsDBNull(10) ? "" : dr.GetString(10)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Registro del error para depuración en Visual Studio
                Debug.WriteLine("Error en GetDetallesAsesor: " + ex.Message);
            }
            // El bloque 'using' cierra automáticamente la conexión, no hace falta el finally

            return lista;
        }

        public List<IndexSeguimiento> GetIndexSeguimientoConFoto(int idarea)
        {
            List<IndexSeguimiento> lista = new List<IndexSeguimiento>();

            try
            {
                // Usamos GetConnection() inyectada desde el constructor para estadias_model_db
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_GetIndexSeguimientoConFoto", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idarea", idarea);

                    connection.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new IndexSeguimiento
                            {
                                // Acceso seguro por nombre de columna
                                Id = dr["IdSeguimiento"] != DBNull.Value ? Convert.ToInt32(dr["IdSeguimiento"]) : 0,
                                Nombre = dr["Nombre"]?.ToString() ?? "",
                                IdUsuario = dr["Matricula"]?.ToString() ?? "",
                                // Corregimos el posible typo en el nombre de columna si el SP lo tiene así
                                AsesorEmpresarial = dr["AsesorEmresarial"]?.ToString() ?? "",
                                AsesorAcademico = dr["NombreAsesor"]?.ToString() ?? "",
                                Paterno = dr["Paterno"]?.ToString() ?? "",
                                Materno = dr["Materno"]?.ToString() ?? "",
                                FechaRegistro = dr["FechaRegistro"] != DBNull.Value ? Convert.ToDateTime(dr["FechaRegistro"]) : DateTime.MinValue,
                                Grado = dr["Grado"]?.ToString() ?? "",
                                Grupo = dr["Grupo"]?.ToString() ?? "",
                                // Manejo seguro de la foto para evitar excepciones de casteo
                                Foto = dr["Foto"] != DBNull.Value ? dr["Foto"].ToString() : null
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en GetIndexSeguimientoConFoto: " + ex.Message);
            }

            return lista;
        }


        public List<IndexSeguimiento> GetIndexSeguimiento()
        {
            List<IndexSeguimiento> lista = new List<IndexSeguimiento>();
            try
            {
                // Usamos GetConnection() inyectada desde el constructor para estadias_model_db
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_GetIndexSeguimiento", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    connection.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            // Inicialización directa para optimizar el rendimiento de la memoria
                            lista.Add(new IndexSeguimiento
                            {
                                Id = dr.GetInt32(0),
                                Nombre = dr.IsDBNull(1) ? "" : dr.GetString(1),
                                IdUsuario = dr.IsDBNull(2) ? "" : dr.GetString(2),
                                AsesorEmpresarial = dr.IsDBNull(3) ? "" : dr.GetString(3),
                                AsesorAcademico = dr.IsDBNull(4) ? "" : dr.GetString(4),
                                Paterno = dr.IsDBNull(5) ? "" : dr.GetString(5),
                                Materno = dr.IsDBNull(6) ? "" : dr.GetString(6),
                                FechaRegistro = dr.IsDBNull(7) ? DateTime.MinValue : dr.GetDateTime(7),
                                Grado = dr.IsDBNull(8) ? "" : dr.GetString(8),
                                Grupo = dr.IsDBNull(9) ? "" : dr.GetString(9)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Registro del error para depuración en Visual Studio
                Debug.WriteLine("Error en GetIndexSeguimiento: " + ex.Message);
            }
            // Los bloques 'using' gestionan el cierre de conexión automáticamente

            return lista;
        }

        public List<IndexSeguimiento> GetIndexSeguimiento(int Area)
        {
            List<IndexSeguimiento> lista = new List<IndexSeguimiento>();
            try
            {
                // Usamos GetConnection() inyectada desde el constructor
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_GetIndexSeguimiento", connection))
                {
                    // Definimos que es un Stored Procedure y pasamos el parámetro correctamente
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idarea", Area);

                    connection.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new IndexSeguimiento
                            {
                                Id = dr.GetInt32(0),
                                Nombre = dr.IsDBNull(1) ? "" : dr.GetString(1),
                                IdUsuario = dr.IsDBNull(2) ? "" : dr.GetString(2),
                                AsesorEmpresarial = dr.IsDBNull(3) ? "" : dr.GetString(3),
                                AsesorAcademico = dr.IsDBNull(4) ? "" : dr.GetString(4),
                                Paterno = dr.IsDBNull(5) ? "" : dr.GetString(5),
                                Materno = dr.IsDBNull(6) ? "" : dr.GetString(6),
                                FechaRegistro = dr.IsDBNull(7) ? DateTime.MinValue : dr.GetDateTime(7),
                                Grado = dr.IsDBNull(8) ? "" : dr.GetString(8),
                                Grupo = dr.IsDBNull(9) ? "" : dr.GetString(9)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Registro del error para depuración en Visual Studio
                Debug.WriteLine($"Error en GetIndexSeguimiento por Área ({Area}): {ex.Message}");
            }

            return lista;
        }

        public List<IndexSeguimiento> GetHistIndexSeguimiento(int Area, int? ida, int? idp)
        {
            List<IndexSeguimiento> lista = new List<IndexSeguimiento>();
            try
            {
                // Usamos GetConnection() inyectada desde el constructor para estadias_model_db
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_GetHistIndexSeguimiento", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Pasamos los parámetros de filtrado (Área, Año y Periodo) de forma segura
                    cmd.Parameters.AddWithValue("@idarea", Area);
                    cmd.Parameters.AddWithValue("@ida", (object)ida ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@idp", (object)idp ?? DBNull.Value);

                    connection.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new IndexSeguimiento
                            {
                                Id = dr.GetInt32(0),
                                Nombre = dr.IsDBNull(1) ? "" : dr.GetString(1),
                                IdUsuario = dr.IsDBNull(2) ? "" : dr.GetString(2),
                                AsesorEmpresarial = dr.IsDBNull(3) ? "" : dr.GetString(3),
                                AsesorAcademico = dr.IsDBNull(4) ? "" : dr.GetString(4),
                                Paterno = dr.IsDBNull(5) ? "" : dr.GetString(5),
                                Materno = dr.IsDBNull(6) ? "" : dr.GetString(6),
                                FechaRegistro = dr.IsDBNull(7) ? DateTime.MinValue : dr.GetDateTime(7),
                                Grado = dr.IsDBNull(8) ? "" : dr.GetString(8),
                                Grupo = dr.IsDBNull(9) ? "" : dr.GetString(9)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Registro del error para depuración en la ventana de Salida de Visual Studio
                Debug.WriteLine("Error en GetHistIndexSeguimiento: " + ex.Message);
            }

            return lista;
        }

        public int GetIdCPA_Mat(string matricula)  // Obtener el IdCPA con la matricula
        {
            int idCPA = 0;
            try
            {
                // Usamos GetConnection() inyectada desde el constructor para estadias_model_db
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("Sp_GetEtapasIDs", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    // Opción 1 del SP: Buscar por matrícula
                    cmd.Parameters.AddWithValue("@op", 1);
                    cmd.Parameters.AddWithValue("@matricula", matricula ?? (object)DBNull.Value);

                    connection.Open();

                    // Usamos ExecuteScalar si el SP solo devuelve un valor único, 
                    // pero manteniendo tu lógica de Reader para mayor compatibilidad con el SP:
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read()) // Usamos 'if' porque solo esperamos un ID por matrícula
                        {
                            idCPA = dr.IsDBNull(0) ? 0 : dr.GetInt32(0);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Registro del error para depuración en Visual Studio
                Debug.WriteLine("Error en GetIdCPA_Mat: " + ex.Message);
                idCPA = 0;
            }

            return idCPA;
        }

        public int GetHistIdCPA_Mat(string matricula, int ida, int idp)  // Obtener el IdCPA con la matricula
        {
            int idCPA = 0;
            try
            {
                // Usamos GetConnection() inyectada desde el constructor para estadias_model_db
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("Sp_GetHistEtapasIDs", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Mapeo seguro de parámetros: Opción 1 (Búsqueda), Matrícula, Año y Periodo
                    cmd.Parameters.AddWithValue("@op", 1);
                    cmd.Parameters.AddWithValue("@matricula", matricula ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@ida", ida);
                    cmd.Parameters.AddWithValue("@idp", idp);

                    connection.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        // Usamos 'if' porque una matrícula solo debe tener un registro por periodo
                        if (dr.Read())
                        {
                            idCPA = dr.IsDBNull(0) ? 0 : dr.GetInt32(0);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Registro del error para depuración en la ventana de Salida de Visual Studio
                Debug.WriteLine("Error en GetHistIdCPA_Mat: " + ex.Message);
                idCPA = 0;
            }

            return idCPA;
        }

        public List<SeguimientoAdministrativo> GetSeguimientoAdministrativos(int idarea)
        {
            List<SeguimientoAdministrativo> lista = new List<SeguimientoAdministrativo>();
            try
            {
                // Usamos GetConnection() inyectada para estadias_model_db
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_GETSeguimientoAdministrativo", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idarea", idarea);

                    connection.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new SeguimientoAdministrativo
                            {
                                // Datos de identificación
                                Grado = dr.IsDBNull(0) ? "" : dr.GetString(0),
                                Grupo = dr.IsDBNull(1) ? "" : dr.GetString(1),
                                Turno = dr.IsDBNull(2) ? "" : dr.GetString(2),
                                Nombre = dr.IsDBNull(3) ? "" : dr.GetString(3),
                                Username = dr.IsDBNull(4) ? "" : dr.GetString(4),
                                Paterno = dr.IsDBNull(5) ? "" : dr.GetString(5),
                                Materno = dr.IsDBNull(6) ? "" : dr.GetString(6),
                                NombreAlumno = dr.IsDBNull(7) ? "" : dr.GetString(7),
                                Id_SegimientoAdmin = dr.IsDBNull(8) ? 0 : dr.GetInt32(8),
                                Matricula = dr.IsDBNull(9) ? "" : dr.GetString(9),

                                // Documento: CV
                                cv = !dr.IsDBNull(10) && dr.GetBoolean(10),
                                cv_fecha = dr.IsDBNull(11) ? DateTime.MinValue : dr.GetDateTime(11),
                                cv_estado = dr.IsDBNull(12) ? "" : dr.GetString(12),
                                cv_nombreArchivo = dr.IsDBNull(13) ? "" : dr.GetString(13),

                                // Documento: SF
                                sf = !dr.IsDBNull(14) && dr.GetBoolean(14),
                                sf_fecha = dr.IsDBNull(15) ? DateTime.MinValue : dr.GetDateTime(15),
                                sf_estado = dr.IsDBNull(16) ? "" : dr.GetString(16),
                                sf_nombreArchivo = dr.IsDBNull(17) ? "" : dr.GetString(17),

                                // Documento: CPA
                                cpa = !dr.IsDBNull(18) && dr.GetBoolean(18),
                                cpa_fecha = dr.IsDBNull(19) ? DateTime.MinValue : dr.GetDateTime(19),
                                cpa_estado = dr.IsDBNull(20) ? "" : dr.GetString(20),
                                cpa_nombreArchivo = dr.IsDBNull(21) ? "" : dr.GetString(21),

                                // Documento: CAA
                                caa = !dr.IsDBNull(22) && dr.GetBoolean(22),
                                caa_fecha = dr.IsDBNull(23) ? DateTime.MinValue : dr.GetDateTime(23),
                                caa_estado = dr.IsDBNull(24) ? "" : dr.GetString(24),
                                caa_nombreArchivo = dr.IsDBNull(25) ? "" : dr.GetString(25),

                                // Documento: RE
                                re = !dr.IsDBNull(26) && dr.GetBoolean(26),
                                re_fecha = dr.IsDBNull(27) ? DateTime.MinValue : dr.GetDateTime(27),
                                re_estado = dr.IsDBNull(28) ? "" : dr.GetString(28),
                                re_nombreArchivo = dr.IsDBNull(29) ? "" : dr.GetString(29),

                                // Documento: DIC
                                dic = !dr.IsDBNull(30) && dr.GetBoolean(30),
                                dic_fecha = dr.IsDBNull(31) ? DateTime.MinValue : dr.GetDateTime(31),
                                dic_estado = dr.IsDBNull(32) ? "" : dr.GetString(32),
                                dic_nombreArchivo = dr.IsDBNull(33) ? "" : dr.GetString(33),

                                // Documento: PROT
                                prot = !dr.IsDBNull(34) && dr.GetBoolean(34),
                                prot_fecha = dr.IsDBNull(35) ? DateTime.MinValue : dr.GetDateTime(35),
                                prot_estado = dr.IsDBNull(36) ? "" : dr.GetString(36),
                                prot_nombreArchivo = dr.IsDBNull(37) ? "" : dr.GetString(37),

                                // Documento: RP
                                rp = !dr.IsDBNull(38) && dr.GetBoolean(38),
                                rp_fecha = dr.IsDBNull(39) ? DateTime.MinValue : dr.GetDateTime(39),
                                rp_estado = dr.IsDBNull(40) ? "" : dr.GetString(40),
                                rp_nombreArchivo = dr.IsDBNull(41) ? "" : dr.GetString(41),

                                // Documento: CTA
                                cta = !dr.IsDBNull(42) && dr.GetBoolean(42),
                                cta_fecha = dr.IsDBNull(43) ? DateTime.MinValue : dr.GetDateTime(43),
                                cta_estado = dr.IsDBNull(44) ? "" : dr.GetString(44),
                                cta_nombreArchivo = dr.IsDBNull(45) ? "" : dr.GetString(45),

                                // Documento: CVIG (Inglés)
                                cvIG = !dr.IsDBNull(46) && dr.GetBoolean(46),
                                cvIG_ESTADO = dr.IsDBNull(47) ? "" : dr.GetString(47),
                                cvIG_nombreArchivo = dr.IsDBNull(48) ? "" : dr.GetString(48),
                                cvIG_fecha = dr.IsDBNull(49) ? DateTime.MinValue : dr.GetDateTime(49),

                                // Datos de contexto
                                Año = dr.IsDBNull(50) ? "" : dr.GetString(50),
                                Periodo = dr.IsDBNull(51) ? "" : dr.GetString(51),
                                IdArea = dr.IsDBNull(52) ? 0 : dr.GetInt32(52),
                                Area = dr.IsDBNull(53) ? "" : dr.GetString(53)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en GetSeguimientoAdministrativos: " + ex.Message);
                throw; // Mantenemos el throw para que el Controller decida cómo mostrar el error
            }

            return lista;
        }

        public List<SeguimientoAdministrativo> GetHistSeguimientoAdministrativos(int idarea, int ida, int idp)
        {
            List<SeguimientoAdministrativo> lista = new List<SeguimientoAdministrativo>();
            try
            {
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_GETHistSeguimientoAdministrativo", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idarea", idarea);
                    cmd.Parameters.AddWithValue("@ida", ida);
                    cmd.Parameters.AddWithValue("@idp", idp);

                    connection.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new SeguimientoAdministrativo
                            {
                                Grado = dr.IsDBNull(0) ? "" : dr.GetString(0),
                                Grupo = dr.IsDBNull(1) ? "" : dr.GetString(1),
                                Turno = dr.IsDBNull(2) ? "" : dr.GetString(2),
                                Nombre = dr.IsDBNull(3) ? "" : dr.GetString(3),
                                Username = dr.IsDBNull(4) ? "" : dr.GetString(4),
                                Paterno = dr.IsDBNull(5) ? "" : dr.GetString(5),
                                Materno = dr.IsDBNull(6) ? "" : dr.GetString(6),
                                NombreAlumno = dr.IsDBNull(7) ? "" : dr.GetString(7),
                                Id_SegimientoAdmin = dr.IsDBNull(8) ? 0 : dr.GetInt32(8),
                                Matricula = dr.IsDBNull(9) ? "" : dr.GetString(9),

                                // CV
                                cv = !dr.IsDBNull(10) && dr.GetBoolean(10),
                                cv_fecha = dr.IsDBNull(11) ? DateTime.MinValue : dr.GetDateTime(11),
                                cv_estado = dr.IsDBNull(12) ? "" : dr.GetString(12),
                                cv_nombreArchivo = dr.IsDBNull(13) ? "" : dr.GetString(13),

                                // SF
                                sf = !dr.IsDBNull(14) && dr.GetBoolean(14),
                                sf_fecha = dr.IsDBNull(15) ? DateTime.MinValue : dr.GetDateTime(15),
                                sf_estado = dr.IsDBNull(16) ? "" : dr.GetString(16),
                                sf_nombreArchivo = dr.IsDBNull(17) ? "" : dr.GetString(17),

                                // CPA
                                cpa = !dr.IsDBNull(18) && dr.GetBoolean(18),
                                cpa_fecha = dr.IsDBNull(19) ? DateTime.MinValue : dr.GetDateTime(19),
                                cpa_estado = dr.IsDBNull(20) ? "" : dr.GetString(20),
                                cpa_nombreArchivo = dr.IsDBNull(21) ? "" : dr.GetString(21),

                                // CAA
                                caa = !dr.IsDBNull(22) && dr.GetBoolean(22),
                                caa_fecha = dr.IsDBNull(23) ? DateTime.MinValue : dr.GetDateTime(23),
                                caa_estado = dr.IsDBNull(24) ? "" : dr.GetString(24),
                                caa_nombreArchivo = dr.IsDBNull(25) ? "" : dr.GetString(25),

                                // RE
                                re = !dr.IsDBNull(26) && dr.GetBoolean(26),
                                re_fecha = dr.IsDBNull(27) ? DateTime.MinValue : dr.GetDateTime(27),
                                re_estado = dr.IsDBNull(28) ? "" : dr.GetString(28),
                                re_nombreArchivo = dr.IsDBNull(29) ? "" : dr.GetString(29),

                                // DIC
                                dic = !dr.IsDBNull(30) && dr.GetBoolean(30),
                                dic_fecha = dr.IsDBNull(31) ? DateTime.MinValue : dr.GetDateTime(31),
                                dic_estado = dr.IsDBNull(32) ? "" : dr.GetString(32),
                                dic_nombreArchivo = dr.IsDBNull(33) ? "" : dr.GetString(33),

                                // PROT
                                prot = !dr.IsDBNull(34) && dr.GetBoolean(34),
                                prot_fecha = dr.IsDBNull(35) ? DateTime.MinValue : dr.GetDateTime(35),
                                prot_estado = dr.IsDBNull(36) ? "" : dr.GetString(36),
                                prot_nombreArchivo = dr.IsDBNull(37) ? "" : dr.GetString(37),

                                // RP
                                rp = !dr.IsDBNull(38) && dr.GetBoolean(38),
                                rp_fecha = dr.IsDBNull(39) ? DateTime.MinValue : dr.GetDateTime(39),
                                rp_estado = dr.IsDBNull(40) ? "" : dr.GetString(40),
                                rp_nombreArchivo = dr.IsDBNull(41) ? "" : dr.GetString(41),

                                // CTA
                                cta = !dr.IsDBNull(42) && dr.GetBoolean(42),
                                cta_fecha = dr.IsDBNull(43) ? DateTime.MinValue : dr.GetDateTime(43),
                                cta_estado = dr.IsDBNull(44) ? "" : dr.GetString(44),
                                cta_nombreArchivo = dr.IsDBNull(45) ? "" : dr.GetString(45),

                                // CVIG
                                cvIG = !dr.IsDBNull(46) && dr.GetBoolean(46),
                                cvIG_ESTADO = dr.IsDBNull(47) ? "" : dr.GetString(47),
                                cvIG_nombreArchivo = dr.IsDBNull(48) ? "" : dr.GetString(48),
                                cvIG_fecha = dr.IsDBNull(49) ? DateTime.MinValue : dr.GetDateTime(49),

                                Año = dr.IsDBNull(50) ? "" : dr.GetString(50),
                                Periodo = dr.IsDBNull(51) ? "" : dr.GetString(51),
                                IdArea = dr.IsDBNull(52) ? 0 : dr.GetInt32(52),
                                Area = dr.IsDBNull(53) ? "" : dr.GetString(53)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en GetHistSeguimientoAdministrativos: " + ex.Message);
                throw;
            }

            return lista;
        }

        public List<VincSegAdmin> GetVincSegAdmins(int op = 1, int? idCarrera = null, int? idArea = null, int? idTurno = null, int? idGrado = null, int? idGrupo = null)
        {
            List<VincSegAdmin> lista = new List<VincSegAdmin>();
            try
            {
                // Usamos GetConnection() inyectada para estadias_model_db
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_GetVincSegAdmin", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Mapeo seguro de parámetros opcionales
                    cmd.Parameters.AddWithValue("@op", op);
                    cmd.Parameters.AddWithValue("@IdCarrera", idCarrera ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@IdArea", idArea ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@IdGrado", idGrado ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@IdGrupo", idGrupo ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@IdTurno", idTurno ?? (object)DBNull.Value);

                    connection.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new VincSegAdmin
                            {
                                // Datos de identificación (índices 0-7)
                                Grado = dr.IsDBNull(0) ? "" : dr.GetString(0),
                                Grupo = dr.IsDBNull(1) ? "" : dr.GetString(1),
                                Turno = dr.IsDBNull(2) ? "" : dr.GetString(2),
                                Area = dr.IsDBNull(3) ? "" : dr.GetString(3),
                                Username = dr.IsDBNull(4) ? "" : dr.GetString(4),
                                Paterno = dr.IsDBNull(5) ? "" : dr.GetString(5),
                                Materno = dr.IsDBNull(6) ? "" : dr.GetString(6),
                                Nombre = dr.IsDBNull(7) ? "" : dr.GetString(7),

                                Id_SegimientoAdmin = dr.IsDBNull(8) ? 0 : dr.GetInt32(8),
                                Matricula = dr.IsDBNull(9) ? "" : dr.GetString(9),

                                // Estatus de documentos y fechas (CV, CVIG, SF, CPA...)
                                cv = !dr.IsDBNull(10) && dr.GetBoolean(10),
                                cv_fecha = dr.IsDBNull(11) ? DateTime.MinValue : dr.GetDateTime(11),
                                cvIG = !dr.IsDBNull(12) && dr.GetBoolean(12),
                                cvIG_fecha = dr.IsDBNull(13) ? DateTime.MinValue : dr.GetDateTime(13),
                                sf = !dr.IsDBNull(14) && dr.GetBoolean(14),
                                sf_fecha = dr.IsDBNull(15) ? DateTime.MinValue : dr.GetDateTime(15),
                                cpa = !dr.IsDBNull(16) && dr.GetBoolean(16),
                                cpa_fecha = dr.IsDBNull(17) ? DateTime.MinValue : dr.GetDateTime(17),
                                caa = !dr.IsDBNull(18) && dr.GetBoolean(18),
                                caa_fecha = dr.IsDBNull(19) ? DateTime.MinValue : dr.GetDateTime(19),
                                re = !dr.IsDBNull(20) && dr.GetBoolean(20),
                                re_fecha = dr.IsDBNull(21) ? DateTime.MinValue : dr.GetDateTime(21),
                                dic = !dr.IsDBNull(22) && dr.GetBoolean(22),
                                dic_fecha = dr.IsDBNull(23) ? DateTime.MinValue : dr.GetDateTime(23),
                                prot = !dr.IsDBNull(24) && dr.GetBoolean(24),
                                prot_fecha = dr.IsDBNull(25) ? DateTime.MinValue : dr.GetDateTime(25),
                                rp = !dr.IsDBNull(26) && dr.GetBoolean(26),
                                rp_fecha = dr.IsDBNull(27) ? DateTime.MinValue : dr.GetDateTime(27),
                                cta = !dr.IsDBNull(28) && dr.GetBoolean(28),
                                cta_fecha = dr.IsDBNull(29) ? DateTime.MinValue : dr.GetDateTime(29),

                                // Datos de contexto (índices 30-37)
                                Año = dr.IsDBNull(30) ? "" : dr.GetString(30),
                                Periodo = dr.IsDBNull(31) ? "" : dr.GetString(31),
                                IdCarrera = dr.IsDBNull(32) ? 0 : dr.GetInt32(32),
                                Carrera = dr.IsDBNull(33) ? "" : dr.GetString(33),
                                IdArea = dr.IsDBNull(34) ? 0 : dr.GetInt32(34),
                                IdTurno = dr.IsDBNull(35) ? 0 : dr.GetInt32(35),
                                IdGrado = dr.IsDBNull(36) ? 0 : dr.GetInt32(36),
                                IdGrupo = dr.IsDBNull(37) ? 0 : dr.GetInt32(37)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en GetVincSegAdmins: " + ex.Message);
                throw;
            }

            return lista;
        }

        public List<Vinculacion> GetVinculacion(int op = 1, int? idCarrera = null, int? idArea = null, int? idTurno = null, int? idGrado = null, int? idGrupo = null)
        {
            List<Vinculacion> lista = new List<Vinculacion>();
            try
            {
                // Usamos GetConnection() inyectada para estadias_model_db
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("Sp_GetVinculacion", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Mapeo seguro de parámetros opcionales para SQL Server
                    cmd.Parameters.AddWithValue("@op", op);
                    cmd.Parameters.AddWithValue("@IdCarrera", (object)idCarrera ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@IdArea", (object)idArea ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@IdGrado", (object)idGrado ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@IdGrupo", (object)idGrupo ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@IdTurno", (object)idTurno ?? DBNull.Value);

                    connection.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Vinculacion
                            {
                                // Datos personales y académicos
                                Username = dr.IsDBNull(0) ? "" : dr.GetString(0),
                                Nombre = dr.IsDBNull(1) ? "" : dr.GetString(1),
                                Paterno = dr.IsDBNull(2) ? "" : dr.GetString(2),
                                Materno = dr.IsDBNull(3) ? "" : dr.GetString(3),
                                Carrera = dr.IsDBNull(4) ? "" : dr.GetString(4),
                                Grado = dr.IsDBNull(5) ? "" : dr.GetString(5),
                                Grupo = dr.IsDBNull(6) ? "" : dr.GetString(6),
                                Turno = dr.IsDBNull(7) ? "" : dr.GetString(7),
                                Periodo = dr.IsDBNull(8) ? "" : dr.GetString(8),
                                Año = dr.IsDBNull(9) ? "" : dr.GetString(9),

                                // Datos sensibles (Validación vital contra nulos)
                                NSS = dr.IsDBNull(10) ? "" : dr.GetString(10),
                                CURP = dr.IsDBNull(11) ? "" : dr.GetString(11),
                                Celular = dr.IsDBNull(12) ? "" : dr.GetString(12),
                                Telefono = dr.IsDBNull(13) ? "" : dr.GetString(13),
                                CorreoElectronico = dr.IsDBNull(14) ? "" : dr.GetString(14),

                                // Datos de la empresa
                                NombreEmpresa = dr.IsDBNull(15) ? "" : dr.GetString(15),
                                NombreEmpresario = dr.IsDBNull(16) ? "" : dr.GetString(16),
                                PuestoEmpresario = dr.IsDBNull(17) ? "" : dr.GetString(17),

                                // Identificadores (IDs)
                                IdCarrera = dr.IsDBNull(18) ? 0 : dr.GetInt32(18),
                                IdArea = dr.IsDBNull(19) ? 0 : dr.GetInt32(19),
                                IdTurno = dr.IsDBNull(20) ? 0 : dr.GetInt32(20),
                                IdGrado = dr.IsDBNull(21) ? 0 : dr.GetInt32(21),
                                IdGrupo = dr.IsDBNull(22) ? 0 : dr.GetInt32(22),
                                IdAño = dr.IsDBNull(23) ? 0 : dr.GetInt32(23),
                                IdPeriodo = dr.IsDBNull(24) ? 0 : dr.GetInt32(24),
                                IdUsuario = dr.IsDBNull(25) ? 0 : dr.GetInt32(25)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en GetVinculacion: " + ex.Message);
                throw;
            }

            return lista;
        }

        // Métodos para Parques Industriales
        public string TestParquesTable()
        {
            try
            {
                // Usamos GetConnection() inyectada desde el constructor
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM ParquesIndustriales", connection))
                {
                    connection.Open();
                    // ExecuteScalar es perfecto para obtener un valor único como un COUNT
                    var result = cmd.ExecuteScalar();
                    int count = result != null ? Convert.ToInt32(result) : 0;

                    return $"Tabla ParquesIndustriales existe con {count} registros";
                }
            }
            catch (Exception ex)
            {
                // En .NET 10, capturamos el error de forma segura para no exponer datos sensibles
                Debug.WriteLine("Error en TestParquesTable: " + ex.Message);
                return $"Error al acceder a la tabla: {ex.Message}";
            }
        }

        public List<ParqueIndustrial> GetParquesIndustriales()
        {
            List<ParqueIndustrial> lista = new List<ParqueIndustrial>();
            try
            {
                string sql = @"SELECT IdParque, NombreParque, Direccion, Colonia, Ciudad, Activo, FechaCreacion 
                       FROM ParquesIndustriales 
                       WHERE Activo = 1 
                       ORDER BY NombreParque";

                // Usamos GetConnection() inyectada desde el constructor
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                    connection.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new ParqueIndustrial
                            {
                                IdParque = dr.GetInt32(0),
                                NombreParque = dr.IsDBNull(1) ? "" : dr.GetString(1),
                                Direccion = dr.IsDBNull(2) ? null : dr.GetString(2),
                                Colonia = dr.IsDBNull(3) ? null : dr.GetString(3),
                                Ciudad = dr.IsDBNull(4) ? "" : dr.GetString(4),
                                Activo = dr.GetBoolean(5),
                                FechaCreacion = dr.IsDBNull(6) ? DateTime.MinValue : dr.GetDateTime(6)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Registro del error para depuración en Visual Studio
                Debug.WriteLine("Error en GetParquesIndustriales: " + ex.Message);
                throw;
            }

            return lista;
        }

        // Método para guardar las preferencias de parques del alumno
        public bool GuardarSolicitudParques(int idSolicitud, List<int> parquesSeleccionados, string matricula)
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    // Iniciamos una transacción para asegurar la integridad de los datos
                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            // 1. Eliminar selecciones previas
                            string sqlDelete = "DELETE FROM SolicitudParques WHERE IdSolicitud = @IdSolicitud";
                            using (SqlCommand cmdDelete = new SqlCommand(sqlDelete, connection, transaction))
                            {
                                cmdDelete.Parameters.AddWithValue("@IdSolicitud", idSolicitud);
                                cmdDelete.ExecuteNonQuery();
                            }

                            // 2. Insertar las nuevas selecciones
                            string sqlInsert = @"INSERT INTO SolicitudParques (IdSolicitud, IdParque, Prioridad, FechaCreacion, Matricula) 
                                         VALUES (@IdSolicitud, @IdParque, @Prioridad, GETDATE(), @Matricula)";

                            for (int i = 0; i < parquesSeleccionados.Count; i++)
                            {
                                using (SqlCommand cmdInsert = new SqlCommand(sqlInsert, connection, transaction))
                                {
                                    cmdInsert.Parameters.AddWithValue("@IdSolicitud", idSolicitud);
                                    cmdInsert.Parameters.AddWithValue("@IdParque", parquesSeleccionados[i]);
                                    cmdInsert.Parameters.AddWithValue("@Prioridad", i + 1);
                                    cmdInsert.Parameters.AddWithValue("@Matricula", matricula ?? (object)DBNull.Value);
                                    cmdInsert.ExecuteNonQuery();
                                }
                            }

                            // Si todo salió bien, confirmamos los cambios en la DB
                            transaction.Commit();
                            return true;
                        }
                        catch (Exception)
                        {
                            // Si algo falla, deshacemos todos los cambios para no dejar datos corruptos
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en GuardarSolicitudParques: " + ex.Message);
                return false;
            }
        }

        // Método para obtener los parques seleccionados por una solicitud
        public List<SolicitudParque> GetParquesPorSolicitud(int idSolicitud)
        {
            List<SolicitudParque> lista = new List<SolicitudParque>();
            try
            {
                string sql = @"SELECT sp.IdSolicitudParque, sp.IdSolicitud, sp.IdParque, sp.Prioridad, sp.FechaCreacion, 
                              pi.NombreParque, 
                              CASE 
                                WHEN pi.Colonia IS NOT NULL THEN pi.Colonia + ', ' + pi.Ciudad 
                                ELSE pi.Ciudad 
                              END as UbicacionParque 
                       FROM SolicitudParques sp 
                       INNER JOIN ParquesIndustriales pi ON sp.IdParque = pi.IdParque 
                       WHERE sp.IdSolicitud = @IdSolicitud 
                       ORDER BY sp.Prioridad";

                // Usamos GetConnection() inyectada desde el constructor
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@IdSolicitud", idSolicitud);

                    connection.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new SolicitudParque
                            {
                                IdSolicitudParque = dr.GetInt32(0),
                                IdSolicitud = dr.GetInt32(1),
                                IdParque = dr.GetInt32(2),
                                Prioridad = dr.GetInt32(3),
                                FechaCreacion = dr.IsDBNull(4) ? DateTime.MinValue : dr.GetDateTime(4),
                                NombreParque = dr.IsDBNull(5) ? "" : dr.GetString(5),
                                UbicacionParque = dr.IsDBNull(6) ? "" : dr.GetString(6)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Registro del error para depuración en Visual Studio
                Debug.WriteLine("Error en GetParquesPorSolicitud: " + ex.Message);
                throw;
            }

            return lista;
        }

        public bool UpdatePreferenciasPorSolicitud(int idSolicitud, string preferencias)
        {
            try
            {
                // Usamos GetConnection() inyectada desde el constructor para estadias_model_db
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("UPDATE Solicitud SET Preferencias = @Preferencias WHERE IdSolicitud = @IdSolicitud", connection))
                {
                    // Protegemos contra nulos: si no hay preferencias, guardamos un string vacío
                    cmd.Parameters.AddWithValue("@Preferencias", preferencias ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@IdSolicitud", idSolicitud);

                    connection.Open();
                    int rows = cmd.ExecuteNonQuery();

                    // Retorna true si se encontró y actualizó el registro
                    return rows > 0;
                }
            }
            catch (Exception ex)
            {
                // Registro del error para depuración en Visual Studio
                Debug.WriteLine("Error en UpdatePreferenciasPorSolicitud: " + ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Obtiene las notas de una solicitud específica directamente de la base de datos
        /// </summary>
        /// <param name="idSolicitud">ID de la solicitud</param>
        /// <returns>Las notas de la solicitud o cadena vacía si no existen</returns>
        public string ObtenerNotasPorSolicitud(int idSolicitud)
        {
            string notas = "";
            try
            {
                // Usamos GetConnection() inyectada desde el constructor para estadias_model_db
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SELECT Notas FROM Solicitud WHERE IdSolicitud = @IdSolicitud", connection))
                {
                    cmd.Parameters.AddWithValue("@IdSolicitud", idSolicitud);

                    connection.Open();
                    // ExecuteScalar es el método más eficiente para traer un solo campo
                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        notas = result.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                // Registro interno del error para depuración en Visual Studio
                Debug.WriteLine("Error en ObtenerNotasPorSolicitud: " + ex.Message);
                notas = "";
            }

            return notas;
        }

        /// <summary>
        /// Actualiza una solicitud completa: estado, preferencias (parques / cadena), observaciones y empresa (si aplica)
        /// </summary>
        public bool ActualizarSolicitudCompleta(int idSolicitud, int idEstado, string preferencias, string observaciones, string empresaColocado = null)
        {
            // Normalizar entradas para evitar errores de truncado en SQL Server
            var pref = (preferencias ?? string.Empty).Trim();
            var obs = (observaciones ?? string.Empty).Trim();
            var emp = (empresaColocado ?? string.Empty).Trim();

            // Validamos límites basados en el esquema de la base de datos de la escuela
            if (pref.Length > 300) pref = pref.Substring(0, 300);
            if (obs.Length > 1000) obs = obs.Substring(0, 1000);
            if (emp.Length > 300) emp = emp.Substring(0, 300);

            try
            {
                // Usamos GetConnection() inyectada desde el constructor
                using (var connection = GetConnection())
                {
                    connection.Open();

                    // 1. Verificar dinámicamente si existe la columna EmpresaColocado
                    // Esto es vital si la base de datos de la UTTN está en proceso de actualización
                    bool existeEmpresaColocado = false;
                    string sqlCheck = "SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Solicitud') AND name = 'EmpresaColocado'";

                    using (var chk = new SqlCommand(sqlCheck, connection))
                    {
                        var val = chk.ExecuteScalar();
                        existeEmpresaColocado = val != null && val != DBNull.Value;
                    }

                    // 2. Construir la consulta según el esquema detectado
                    string sql = existeEmpresaColocado
                        ? @"UPDATE dbo.Solicitud 
                    SET IdEstado = @IdEstado, 
                        Preferencias = @Preferencias, 
                        Observaciones = @Observaciones, 
                        EmpresaColocado = @EmpresaColocado 
                    WHERE IdSolicitud = @IdSolicitud"
                        : @"UPDATE dbo.Solicitud 
                    SET IdEstado = @IdEstado, 
                        Preferencias = @Preferencias, 
                        Observaciones = @Observaciones 
                    WHERE IdSolicitud = @IdSolicitud";

                    using (var cmd = new SqlCommand(sql, connection))
                    {
                        cmd.Parameters.AddWithValue("@IdSolicitud", idSolicitud);
                        cmd.Parameters.AddWithValue("@IdEstado", idEstado);
                        cmd.Parameters.AddWithValue("@Preferencias", pref);
                        cmd.Parameters.AddWithValue("@Observaciones", obs);

                        if (existeEmpresaColocado)
                            cmd.Parameters.AddWithValue("@EmpresaColocado", emp);

                        int filas = cmd.ExecuteNonQuery();
                        return filas > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                // Registro del error para depuración en Visual Studio sin exponer datos al usuario
                Debug.WriteLine("Error en ActualizarSolicitudCompleta: " + ex.Message);
                return false;
            }
        }

        public bool UpdateCPA(CPA cpa)
        {
            bool resultado = false;

            try
            {
                string sqlQuery = @"UPDATE CPA1 SET 
                             Nombre = @Nombre, 
                             IdArea = @IdArea, 
                             NombreEmpresa = @NombreEmpresa, 
                             NombreEmpresario = @NombreEmpresario, 
                             PuestoEmpresario = @PuestoEmpresario, 
                             IdGrado = @IdGrado, 
                             IdGrupo = @IdGrupo, 
                             IdTurno = @IdTurno, 
                             IdUsuario = @IdUsuario, 
                             Celular = @Celular, 
                             Telefono = @Telefono, 
                             NSS = @NSS, 
                             CURP = @CURP, 
                             CorreoElectronico = @CorreoElectronico, 
                             FechaActualizacion = GETDATE() 
                           WHERE IdCPA = @IdCPA";

                // Usamos GetConnection() inyectada desde el constructor
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand(sqlQuery, connection))
                {
                    // Parámetros obligatorios
                    cmd.Parameters.AddWithValue("@IdCPA", cpa.IdCPA);
                    cmd.Parameters.AddWithValue("@Nombre", cpa.Nombre ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@IdArea", cpa.IdArea);
                    cmd.Parameters.AddWithValue("@IdGrado", cpa.IdGrado);
                    cmd.Parameters.AddWithValue("@IdGrupo", cpa.IdGrupo);
                    cmd.Parameters.AddWithValue("@IdTurno", cpa.IdTurno);
                    cmd.Parameters.AddWithValue("@IdUsuario", cpa.IdUsuario);

                    // Parámetros opcionales con validación de nulos/vacíos
                    cmd.Parameters.AddWithValue("@NombreEmpresa", string.IsNullOrEmpty(cpa.NombreEmpresa) ? DBNull.Value : (object)cpa.NombreEmpresa);
                    cmd.Parameters.AddWithValue("@NombreEmpresario", string.IsNullOrEmpty(cpa.NombreEmpresario) ? DBNull.Value : (object)cpa.NombreEmpresario);
                    cmd.Parameters.AddWithValue("@PuestoEmpresario", string.IsNullOrEmpty(cpa.PuestoEmpresario) ? DBNull.Value : (object)cpa.PuestoEmpresario);
                    cmd.Parameters.AddWithValue("@Celular", string.IsNullOrEmpty(cpa.Celular) ? DBNull.Value : (object)cpa.Celular);
                    cmd.Parameters.AddWithValue("@Telefono", string.IsNullOrEmpty(cpa.Telefono) ? DBNull.Value : (object)cpa.Telefono);
                    cmd.Parameters.AddWithValue("@NSS", string.IsNullOrEmpty(cpa.NSS) ? DBNull.Value : (object)cpa.NSS);
                    cmd.Parameters.AddWithValue("@CURP", string.IsNullOrEmpty(cpa.CURP) ? DBNull.Value : (object)cpa.CURP);
                    cmd.Parameters.AddWithValue("@CorreoElectronico", string.IsNullOrEmpty(cpa.CorreoElectronico) ? DBNull.Value : (object)cpa.CorreoElectronico);

                    connection.Open();

                    int filasAfectadas = cmd.ExecuteNonQuery();
                    resultado = filasAfectadas > 0;
                }
            }
            catch (Exception ex)
            {
                // Registro del error para depuración en Visual Studio
                Debug.WriteLine("Error en UpdateCPA: " + ex.Message);
                resultado = false;
            }

            return resultado;
        }
        public bool DeleteCPA(int idCPA)
        {
            bool resultado = false;

            try
            {
                // Usamos GetConnection() inyectada desde el constructor para estadias_model_db
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("DELETE FROM CPA1 WHERE IdCPA = @IdCPA", connection))
                {
                    // Parámetro tipado para evitar cualquier intento de inyección SQL
                    cmd.Parameters.AddWithValue("@IdCPA", idCPA);

                    connection.Open();

                    // Ejecutamos la eliminación y verificamos si el registro existía
                    int filasAfectadas = cmd.ExecuteNonQuery();
                    resultado = filasAfectadas > 0;
                }
            }
            catch (Exception ex)
            {
                // Registro del error para depuración en Visual Studio
                Debug.WriteLine("Error en DeleteCPA: " + ex.Message);
                resultado = false;
            }

            return resultado;
        }

        public int EliminarEtapa(int idindex, int etapa)
        {
            int res = 0;
            try
            {
                // Usamos GetConnection() inyectada desde el constructor
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("EliminarEtapa", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id", idindex);
                    cmd.Parameters.AddWithValue("@etapa", etapa);

                    connection.Open();
                    var result = cmd.ExecuteScalar();
                    res = result != null ? Convert.ToInt32(result) : 0;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en EliminarEtapa: " + ex.Message);
                res = 0;
            }
            return res;
        }

        public List<IndexSeguimiento> GetAllIndexSeguimiento()
        {
            List<IndexSeguimiento> lista = new List<IndexSeguimiento>();
            try
            {
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_GetAllIndexSeguimiento", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    connection.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new IndexSeguimiento
                            {
                                Id = dr.GetInt32(0),
                                Nombre = dr.IsDBNull(1) ? "" : dr.GetString(1),
                                IdUsuario = dr.IsDBNull(2) ? "" : dr.GetString(2), // Matrícula
                                AsesorEmpresarial = dr.IsDBNull(3) ? "" : dr.GetString(3),
                                AsesorAcademico = dr.IsDBNull(4) ? "" : dr.GetString(4),
                                Paterno = dr.IsDBNull(5) ? "" : dr.GetString(5),
                                Materno = dr.IsDBNull(6) ? "" : dr.GetString(6),
                                FechaRegistro = dr.IsDBNull(7) ? DateTime.MinValue : dr.GetDateTime(7),
                                Grado = dr.IsDBNull(8) ? "" : dr.GetString(8),
                                Grupo = dr.IsDBNull(9) ? "" : dr.GetString(9)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en GetAllIndexSeguimiento: " + ex.Message);
            }
            return lista;
        }


        public List<Usuario> GetAllUsuarios()
        {
            List<Usuario> lista = new List<Usuario>();
            try
            {
                // Query con las 11 columnas (índices del 0 al 10)
                string query = "SELECT IdUsuario, IdPerfil, Nombre, Paterno, Materno, Username, Contraseña, CorreoElectronico, IdArea, Estado, MicrosoftIdentifier FROM Usuario1";

                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    connection.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Usuario
                            {
                                IdUsuario = dr.GetInt32(0),
                                IdPerfil = dr.GetInt32(1),
                                Nombre = dr.IsDBNull(2) ? "" : dr.GetString(2),
                                Paterno = dr.IsDBNull(3) ? "" : dr.GetString(3),
                                Materno = dr.IsDBNull(4) ? "" : dr.GetString(4),
                                Username = dr.IsDBNull(5) ? "" : dr.GetString(5).Trim(),
                                // Columna 6: Contraseña (VITAL para el login)
                                Contraseña = dr.IsDBNull(6) ? "" : dr.GetString(6).Trim(),
                                CorreoElectronico = dr.IsDBNull(7) ? "" : dr.GetString(7),
                                IdArea = dr.IsDBNull(8) ? 0 : dr.GetInt32(8),
                                // Columna 9: Estado (Conversión a bool)
                                Estado = dr.IsDBNull(9) ? false : dr.GetBoolean(9),
                                // Columna 10: MicrosoftIdentifier
                                MicrosoftIdentifier = dr.IsDBNull(10) ? "" : dr.GetString(10)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en GetAllUsuarios: " + ex.Message);
            }
            return lista;
        }
        public List<Seguimiento> GetAllSeguimiento()
        {
            List<Seguimiento> lista = new List<Seguimiento>();
            try
            {
                // Especificamos columnas para optimizar el rendimiento de la base de datos
                string query = "SELECT * FROM Seguimiento";



                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    connection.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Seguimiento
                            {
                                IdSeguimiento = dr.GetInt32(0),
                                IdAsesor = dr.IsDBNull(1) ? 0 : dr.GetInt32(1),
                                CorreoElectronicoAsesor = dr.IsDBNull(2) ? "" : dr.GetString(2),
                                TelefonoAsesor = dr.IsDBNull(3) ? "" : dr.GetString(3),
                                AsesorEmpresarial = dr.IsDBNull(4) ? "" : dr.GetString(4),
                                CorreoElectronicoEmpresario = dr.IsDBNull(5) ? "" : dr.GetString(5),
                                TelefonoEmpresario = dr.IsDBNull(6) ? "" : dr.GetString(6),
                                Proyecto = dr.IsDBNull(7) ? "" : dr.GetString(7),
                                Objetivo = dr.IsDBNull(8) ? "" : dr.GetString(8),
                                Descripcion = dr.IsDBNull(9) ? "" : dr.GetString(9),
                                FechaRegistro = dr.IsDBNull(10) ? DateTime.MinValue : dr.GetDateTime(10),
                                IdUsuario = dr.IsDBNull(11) ? "" : dr.GetString(11), // Matrícula
                                Nombre = dr.IsDBNull(12) ? "" : dr.GetString(12)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error en GetAllSeguimiento: " + ex.Message);
            }

            return lista;
        }
        public List<Asesor> GetAllAsesores()
        {
            List<Asesor> lista = new List<Asesor>();
            try
            {
                // Mantenemos el SELECT * tal como lo pediste
                string query = "SELECT * FROM Asesores";

                // Usamos GetConnection() inyectada desde el constructor para estadias_model_db
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    connection.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Asesor
                            {
                                IdAsesor = dr.GetInt32(0),
                                Nombre = dr.IsDBNull(1) ? "" : dr.GetString(1),
                                Paterno = dr.IsDBNull(2) ? "" : dr.GetString(2),
                                Materno = dr.IsDBNull(3) ? "" : dr.GetString(3),
                                Telefono = dr.IsDBNull(4) ? "" : dr.GetString(4),
                                CorreoElectronico = dr.IsDBNull(5) ? "" : dr.GetString(5),
                                Username = dr.IsDBNull(6) ? "" : dr.GetString(6),
                                // Traemos el campo Password1 tal como está en tu original
                                Password1 = dr.IsDBNull(7) ? "" : dr.GetString(7),
                                IdArea = dr.IsDBNull(8) ? 0 : dr.GetInt32(8)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Registro del error para depuración en Visual Studio
                Debug.WriteLine("Error en GetAllAsesores: " + ex.Message);
                lista = new List<Asesor>();
            }

            return lista;
        }

        public List<FirmaSelloArea> GetFirmasSellosArea()
        {
            List<FirmaSelloArea> lista = new List<FirmaSelloArea>();

            try
            {
                // Usamos GetConnection() inyectada desde el constructor para estadias_model_db
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_GetFirmaSelloArea", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    connection.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            // Mantenemos la estructura de tu objeto original
                            lista.Add(new FirmaSelloArea
                            {
                                IdFirmaSello = dr.GetInt32(0),
                                IdArea = dr.GetInt32(1),
                                RutaFirma = dr.IsDBNull(2) ? null : dr.GetString(2),
                                RutaSello = dr.IsDBNull(3) ? null : dr.GetString(3),
                                FirmaTop = dr.GetDouble(4),
                                FirmaLeft = dr.GetDouble(5),
                                FirmaHeight = dr.GetDouble(6),
                                SelloTop = dr.GetDouble(7),
                                SelloLeft = dr.GetDouble(8),
                                SelloHeight = dr.GetDouble(9),
                                Activo = dr.GetBoolean(10),
                                UltimaModificacion = dr.GetDateTime(11),
                                UsuarioModifico = dr.IsDBNull(12) ? null : dr.GetString(12)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Registro del error para depuración en Visual Studio
                Debug.WriteLine("Error en GetFirmasSellosArea: " + ex.Message);
                lista = new List<FirmaSelloArea>();
            }

            return lista;
        }

        public FirmaSelloArea GetFirmaSelloAreaByIdArea(int idArea)
        {
            FirmaSelloArea f = null;

            try
            {
                // Usamos GetConnection() inyectada desde el constructor para estadias_model_db
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_GetFirmaSelloAreaByIdArea", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdArea", idArea);

                    connection.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read()) // Usamos 'if' porque solo esperamos un registro por área
                        {
                            f = new FirmaSelloArea
                            {
                                IdFirmaSello = dr.GetInt32(0),
                                IdArea = dr.GetInt32(1),
                                RutaFirma = dr.IsDBNull(2) ? null : dr.GetString(2),
                                RutaSello = dr.IsDBNull(3) ? null : dr.GetString(3),
                                FirmaTop = dr.GetDouble(4),
                                FirmaLeft = dr.GetDouble(5),
                                FirmaHeight = dr.GetDouble(6),
                                SelloTop = dr.GetDouble(7),
                                SelloLeft = dr.GetDouble(8),
                                SelloHeight = dr.GetDouble(9),
                                Activo = dr.GetBoolean(10),
                                UltimaModificacion = dr.GetDateTime(11),
                                UsuarioModifico = dr.IsDBNull(12) ? null : dr.GetString(12)
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Registro del error para depuración en la ventana de Salida de Visual Studio
                Debug.WriteLine($"Error en GetFirmaSelloAreaByIdArea ({idArea}): {ex.Message}");
                f = null;
            }

            return f;
        }
        public void SaveFirmaSelloArea(FirmaSelloArea f)
        {
            try
            {
                // Usamos GetConnection() inyectada desde el constructor para estadias_model_db
                using (var connection = GetConnection())
                using (SqlCommand cmd = new SqlCommand("SP_SaveFirmaSelloArea", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Mapeo de parámetros respetando tu lógica original
                    cmd.Parameters.AddWithValue("@IdFirmaSello", f.IdFirmaSello);
                    cmd.Parameters.AddWithValue("@IdArea", f.IdArea);
                    cmd.Parameters.AddWithValue("@RutaFirma", (object)f.RutaFirma ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@RutaSello", (object)f.RutaSello ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@FirmaTop", f.FirmaTop);
                    cmd.Parameters.AddWithValue("@FirmaLeft", f.FirmaLeft);
                    cmd.Parameters.AddWithValue("@FirmaHeight", f.FirmaHeight);
                    cmd.Parameters.AddWithValue("@SelloTop", f.SelloTop);
                    cmd.Parameters.AddWithValue("@SelloLeft", f.SelloLeft);
                    cmd.Parameters.AddWithValue("@SelloHeight", f.SelloHeight);
                    cmd.Parameters.AddWithValue("@Activo", f.Activo);
                    cmd.Parameters.AddWithValue("@UsuarioModifico", (object)f.UsuarioModifico ?? DBNull.Value);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                // Registro del error para depuración en la ventana de Salida de Visual Studio
                Debug.WriteLine("Error en SaveFirmaSelloArea: " + ex.Message);
            }
            // Los bloques 'using' gestionan el cierre de conexión automáticamente, eliminando el finally
        }
    }
}