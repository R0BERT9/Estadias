using EstadiasUTTN.ViewModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Web;

namespace EstadiasUTTN.Models
{
    public class DBConnection
    {
        //static string connString = "Data Source=Personal;Initial Catalog=EstadiasUTTN;Integrated Security=True;";
        //static string connString = "Data Source=Personal;Initial Catalog=EstadiasUTTN;Integrated Security=True;";
        // static string connString = "Data Source=201.174.6.168;Initial Catalog=EstadiasUTTN;User ID=sa;Password=TicUtt2017";
        //static string connString = "Data Source=HP-VICTUS\\SQLEXPRESS;Initial Catalog=Test_EstadiasUTTN;Integrated Security=True;MultipleActiveResultSets=True;TrustServerCertificate=True";

        // Cadena de conexión para Test_Tutorias
        //static string connStringTutorias = "Data Source=HP-VICTUS\\SQLEXPRESS;Initial Catalog=Test_Tutorias;Integrated Security=True;MultipleActiveResultSets=True;TrustServerCertificate=True";

        /*static string connString = *//*"Data Source=201.174.6.168;Initial Catalog=EstadiasUTTN;Persist Security Info=True;User ID=sa;Password=TicUtt2017";*/

        static string connString = "Data Source=172.16.0.149;Initial Catalog=EstadiasUTTN;User ID=sa;Password=TicUtt2017";
        static string connStringTutorias = "Data Source=172.16.0.149;Initial Catalog=Tutorias;User ID=sa;Password=TicUtt2017";
        static string connStringGestionUsuarios = "Data Source=172.16.0.149;Initial Catalog=GestionUsuarios;User ID=sa;Password=TicUtt2017";

        //static string connString = "Data Source=LAPTOP-HJ97A1UG\\SQLEXPRESS01;Initial Catalog=Test_EstadiasUTTN;Integrated Security=true;";
        //static string connStringTutorias = "Data Source=LAPTOP-HJ97A1UG\\SQLEXPRESS01;Initial Catalog=Test_Tutorias;Integrated Security=True;";


        SqlConnection conn = new SqlConnection(connString);
        SqlConnection connTutorias = new SqlConnection(connStringTutorias);
        SqlConnection connGestionUsuarios = new SqlConnection(connStringGestionUsuarios);

        public Usuario Login(string user, string contra)
        {

            string sql = "SELECT * FROM Usuario1 WHERE (Username=@user) AND (Contraseña=@pass)";

            SqlCommand cmd = new SqlCommand(sql, conn);

            conn.Open();

            cmd.Parameters.AddWithValue("@user", user);
            cmd.Parameters.AddWithValue("@pass", contra);
            SqlDataReader dr = cmd.ExecuteReader();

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
            conn.Close();
            return usuario;
        }

        public int SetSeguimientoAdministrativo(int idSeguimientoAdministrativo, string matricula, string campo, int op)
        {
            int res = 0;
            SqlCommand cmd = new SqlCommand("SP_SetSeguimientoAdministrativo", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@idSegAdmin", idSeguimientoAdministrativo);
            cmd.Parameters.AddWithValue("@matricula", matricula);
            cmd.Parameters.AddWithValue("@campo", campo);
            cmd.Parameters.AddWithValue("@op", op);
            conn.Open();
            res = 0;
            object a = cmd.ExecuteScalar();
            if (a != null)
                res = (int)a;
            conn.Close();
            return res;
        }

        public ProgresoUsuarioPlataforma GetProgresoUsuarioPlataforma(string matricula)
        {
            ProgresoUsuarioPlataforma PUP = new ProgresoUsuarioPlataforma();
            SqlCommand cmd = new SqlCommand("SP_GetProgresoUsuarioPlataforma", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@matricula", matricula);
            conn.Open();
            try
            {
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    PUP.IdCPA = !dr.IsDBNull(0) ? dr.GetInt32(0) : 0;
                    PUP.IdAvance = !dr.IsDBNull(1) ? dr.GetInt32(1) : 0;
                    PUP.IdSeguimiento = !dr.IsDBNull(2) ? dr.GetInt32(2) : 0;
                    PUP.IdUsuario = dr.GetInt32(3);
                    PUP.Username = dr.GetString(4);
                    PUP.IdArea = dr.GetInt32(5);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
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
        public List<ProyectoIntegracion.Models.GestionUsuarios.Alumno> GetAlumnos()
        {
            var lista = new List<ProyectoIntegracion.Models.GestionUsuarios.Alumno>();
            try
            {
                string sql = "SELECT IdAlumno, Nombre, ApellidoPaterno, ApellidoMaterno, Matricula, Contrasena, CorreoElectronico, IdCarrera, Cuatrimestre, RegistradoEstadias, Habilitado, FechaRegistro, FechaSesion, MicrosoftIdentifier, TokenSesion FROM Alumnos";
                SqlCommand cmd = new SqlCommand(sql, connGestionUsuarios);
                connGestionUsuarios.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    var alumno = new ProyectoIntegracion.Models.GestionUsuarios.Alumno
                    {
                        IdAlumno = dr.GetInt32(0),
                        Nombre = dr.GetString(1),
                        ApellidoPaterno = dr.GetString(2),
                        ApellidoMaterno = dr.GetString(3),
                        Matricula = dr.GetString(4),
                        Contrasena = dr.GetString(5),
                        CorreoElectronico = dr.GetString(6),
                        IdCarrera = dr.GetInt32(7),
                        Cuatrimestre = dr.GetInt32(8),
                        RegistradoEstadias = dr.GetBoolean(9),
                        Habilitado = dr.GetBoolean(10),
                        FechaRegistro = dr.IsDBNull(11) ? (DateTime?)null : dr.GetDateTime(11),
                        FechaSesion = dr.IsDBNull(12) ? (DateTime?)null : dr.GetDateTime(12),
                        MicrosoftIdentifier = dr.IsDBNull(13) ? null : dr.GetString(13),
                        TokenSesion = dr.IsDBNull(14) ? null : dr.GetString(14)
                    };
                    lista.Add(alumno);
                }
                connGestionUsuarios.Close();
            }
            catch (Exception ex)
            {
                lista = new List<ProyectoIntegracion.Models.GestionUsuarios.Alumno>();
            }
            finally
            {
                if (connGestionUsuarios.State == ConnectionState.Open)
                    connGestionUsuarios.Close();
            }
            return lista;
        }

        public bool ActualizarEstadoDocumento(int idSolicitud, string tipo, bool estado)
        {
            try
            {
                string campo = "";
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

                string sql = $"UPDATE Solicitud SET {campo} = @estado WHERE IdSolicitud = @idSolicitud";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@estado", estado);
                    cmd.Parameters.AddWithValue("@idSolicitud", idSolicitud);

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    conn.Close();
                    return rows > 0;
                }
            }
            catch
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
                return false;
            }
        }

        public List<Solicitud> getSolicitudesFiltered(int? idn = null, int? ide = null, int? idc = null, int? idgrado = null, int? idgrupo = null, int? currentOp = 0)
        {
            List<Solicitud> objLista = new List<Solicitud>();

            {
                try
                {
                    SqlCommand cmd = new SqlCommand("SP_GetSolicitudFiltered", conn);
                    cmd.Parameters.AddWithValue("idc", idc);
                    cmd.Parameters.AddWithValue("idn", idn);
                    cmd.Parameters.AddWithValue("ide", ide);
                    cmd.Parameters.AddWithValue("idgrado", idgrado);
                    cmd.Parameters.AddWithValue("idgrupo", idgrupo);
                    cmd.Parameters.AddWithValue("currentOp", currentOp);
                    cmd.CommandType = CommandType.StoredProcedure;
                    conn.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    objLista.Clear();
                    while (dr.Read())
                    {
                        Solicitud Alumnos = new Solicitud();

                        Alumnos.IdUsuario = Convert.ToInt32(dr["IdUsuario"]);
                        Alumnos.Nombre = dr["Nombre"].ToString();
                        Alumnos.Paterno = dr["Paterno"].ToString();
                        Alumnos.Materno = dr["Materno"].ToString();
                        Alumnos.Username = dr["Username"].ToString();
                        Alumnos.CorreoElectronico = dr["CorreoElectronico"].ToString();
                        Alumnos.NombreNivel = dr["NombreNivel"].ToString();
                        Alumnos.NombreEstado = dr["NombreEstado"].ToString();
                        Alumnos.IdSolicitud = Convert.ToInt32(dr["IdSolicitud"]);
                        Alumnos.CV_español_ruta = dr["CV_español_ruta"].ToString();
                        Alumnos.CV_ingles_ruta = dr["CV_ingles_ruta"].ToString();
                        Alumnos.Preferencias = dr["Preferencias"].ToString();
                        Alumnos.NombreGrado = dr["Grado"].ToString();
                        Alumnos.NombreGrupo = dr["Grupo"].ToString();
                        Alumnos.Carrera = dr["Area"].ToString();
                        Alumnos.Periodo = dr["Periodo"].ToString();
                        Alumnos.IdGrado = Convert.ToInt32(dr["IdGrado"]);
                        Alumnos.IdGrupo = Convert.ToInt32(dr["IdGrupo"]);
                        Alumnos.IdNivel = Convert.ToInt32(dr["IdNivel"]);
                        Alumnos.IdEstado = Convert.ToInt32(dr["IdEstado"]);
                        Alumnos.IdPeriodo = Convert.ToInt32(dr["IdPeriodo"]);
                        Alumnos.IdCarrera = Convert.ToInt32(dr["IdArea"]);
                        Alumnos.Año = Convert.ToInt32(dr["Año"]);
                        Alumnos.Observaciones = dr["Observaciones"].ToString();
                        //Para treaer los estados de los documentos
                        Alumnos.EstadoCVEspañol = dr["EstadoCVEspañol"] != DBNull.Value ? (bool?)dr["EstadoCVEspañol"] : null;
                        Alumnos.EstadoCVIngles = dr["EstadoCVIngles"] != DBNull.Value ? (bool?)dr["EstadoCVIngles"] : null;
                        Alumnos.EstadoSeguroFacultativo = dr["EstadoSeguroFacultativo"] != DBNull.Value ? (bool?)dr["EstadoSeguroFacultativo"] : null;

                        try
                        {
                            Alumnos.Notas = dr["Notas"] != DBNull.Value ? dr["Notas"].ToString() : "";
                        }
                        catch
                        {
                            Alumnos.Notas = ""; // Valor por defecto si la columna no existe
                        }

                        Alumnos.Constancia_IMSS_ruta = dr["Constancia_IMSS_ruta"].ToString();
                        objLista.Add(Alumnos);

                    }
                    conn.Close();

                    // Después de cargar todos los datos, consultar las notas directamente
                    foreach (var alumno in objLista)
                    {
                        alumno.Notas = ObtenerNotasPorSolicitud(alumno.IdSolicitud);
                    }

                }
                catch (Exception Ex)
                {


                }
                finally
                {

                    conn.Close();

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
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
                    conn.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            usuario = new Usuario();
                            usuario.IdUsuario = Convert.ToInt32(dr["IdUsuario"]);
                            usuario.IdPerfil = Convert.ToInt32(dr["IdPerfil"]);
                            usuario.Nombre = dr["Nombre"].ToString();
                            usuario.Paterno = dr["Paterno"].ToString();
                            usuario.Materno = dr["Materno"].ToString();
                            usuario.Username = dr["Username"].ToString();
                            usuario.Contraseña = dr["Contraseña"].ToString();
                            usuario.CorreoElectronico = dr["CorreoElectronico"].ToString();
                            usuario.IdArea = Convert.ToInt32(dr["IdArea"]);
                            if (!dr.IsDBNull(dr.GetOrdinal("MicrosoftIdentifier")))
                            {
                                usuario.MicrosoftIdentifier = dr["MicrosoftIdentifier"].ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error en GetUsuarioById: " + ex.Message);
            }
            finally
            {
                if (conn.State == System.Data.ConnectionState.Open)
                {
                    conn.Close();
                }
            }
            return usuario;
        }

        // Método para obtener datos de teléfono desde Tutorias
        public (string celular, string telefono) GetTelefonosByMatricula(string matricula)
        {
            string celular = "";
            string telefono = "";
            try
            {
                string sql = "SELECT Celular, Telefono FROM DatosPersonales WHERE Matricula = @matricula";
                SqlCommand cmd = new SqlCommand(sql, connTutorias);
                cmd.Parameters.AddWithValue("@matricula", matricula);

                connTutorias.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    celular = dr["Celular"]?.ToString() ?? "";
                    telefono = dr["Telefono"]?.ToString() ?? "";
                }
                connTutorias.Close();
            }
            catch (Exception ex)
            {
                // Log error if needed
            }
            finally
            {
                if (connTutorias.State == ConnectionState.Open)
                {
                    connTutorias.Close();
                }
            }
            return (celular, telefono);
        }

        // Método para obtener Colonia y Ciudad desde Tutorias
        public (string colonia, string ciudad) GetColoniaCiudadByMatricula(string matricula)
        {
            string colonia = "";
            string ciudad = "";
            try
            {
                string sql = @"
                    SELECT 
                        c.Nombre as NombreColonia,
                        ci.Nombre as NombreCiudad
                    FROM DatosPersonales dp
                    LEFT JOIN Colonias c ON dp.IdColonia = c.Id
                    LEFT JOIN Ciudads ci ON dp.IdCiudad = ci.Id
                    WHERE dp.Matricula = @matricula";

                SqlCommand cmd = new SqlCommand(sql, connTutorias);
                cmd.Parameters.AddWithValue("@matricula", matricula);

                connTutorias.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    colonia = dr["NombreColonia"]?.ToString() ?? "";
                    ciudad = dr["NombreCiudad"]?.ToString() ?? "";
                }
                connTutorias.Close();
            }
            catch (Exception ex)
            {
                // Log error if needed
            }
            finally
            {
                if (connTutorias.State == ConnectionState.Open)
                {
                    connTutorias.Close();
                }
            }
            return (colonia, ciudad);
        }

        public string GetMicrosoftIdentifierByMatricula(string matricula)
        {
            string identifier = null;

            string query = @"SELECT MicrosoftIdentifier 
                     FROM dbo.Alumnos 
                     WHERE Matricula = @Matricula AND MicrosoftIdentifier IS NOT NULL;";

            using (SqlCommand cmd = new SqlCommand(query, this.connGestionUsuarios))
            {
                cmd.Parameters.AddWithValue("@Matricula", matricula);
                try
                {
                    this.connGestionUsuarios.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        identifier = result.ToString();
                    }
                }
                catch (Exception ex)
                {
                    // Maneja el error como prefieras (log, etc.)
                    System.Diagnostics.Debug.WriteLine("Error al buscar MicrosoftIdentifier: " + ex.Message);
                }
                finally
                {
                    if (this.connGestionUsuarios.State == System.Data.ConnectionState.Open)
                    {
                        this.connGestionUsuarios.Close();
                    }
                }
            }
            return identifier;
        }

        public ProyectoIntegracion.Models.GestionUsuarios.Alumno GetAlumnoByMatricula(string matricula)
        {
            ProyectoIntegracion.Models.GestionUsuarios.Alumno alumno = null;
            try
            {
                string sql = "SELECT * FROM Alumnos WHERE Matricula = @Matricula";
                SqlCommand cmd = new SqlCommand(sql, connGestionUsuarios);
                cmd.Parameters.AddWithValue("@Matricula", matricula);

                connGestionUsuarios.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    alumno = new ProyectoIntegracion.Models.GestionUsuarios.Alumno
                    {
                        Nombre = dr["Nombre"].ToString(),
                        ApellidoPaterno = dr["ApellidoPaterno"].ToString(),
                        ApellidoMaterno = dr["ApellidoMaterno"].ToString(),
                        CorreoElectronico = dr["CorreoElectronico"].ToString(),
                        MicrosoftIdentifier = dr.IsDBNull(dr.GetOrdinal("MicrosoftIdentifier")) ? null : dr["MicrosoftIdentifier"].ToString(),
                        // --- LÍNEA AGREGADA ---
                        IdCarrera = Convert.ToInt32(dr["IdCarrera"])
                    };
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error en GetAlumnoByMatricula: " + ex.Message);
            }
            finally
            {
                if (connGestionUsuarios.State == System.Data.ConnectionState.Open)
                    connGestionUsuarios.Close();
            }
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

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@IdSolicitud", idSolicitud);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                List<string> parques = new List<string>();
                while (dr.Read())
                {
                    parques.Add(dr.GetString(0));
                }

                // Si no hay parques en la tabla relacional, regresar vacío para que aplique el fallback
                parquesSeleccionados = parques.Count > 0 ? string.Join(", ", parques) : "";
            }
            catch
            {
                parquesSeleccionados = "";
            }
            finally
            {
                conn.Close();
            }
            return parquesSeleccionados;
        }


        // Método para actualizar las notas de una solicitud
        public bool ActualizarNotas(int idSolicitud, string notas)
        {
            try
            {
                string sql = "UPDATE Solicitud SET Notas = @Notas WHERE IdSolicitud = @IdSolicitud";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Notas", notas ?? "");
                cmd.Parameters.AddWithValue("@IdSolicitud", idSolicitud);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                conn.Close();
            }
        }

        // Método mejorado para obtener solicitudes con datos de teléfono, colonia y ciudad
        public List<Solicitud> getSolicitudesFilteredWithPhones(int? idn = null, int? ide = null, int? idc = null, int? idgrado = null, int? idgrupo = null, int? currentOp = 0)
        {
            List<Solicitud> objLista = getSolicitudesFiltered(idn, ide, idc, idgrado, idgrupo, currentOp);

            foreach (var solicitud in objLista)
            {
                var (celular, telefono) = GetTelefonosByMatricula(solicitud.Username);
                var (colonia, ciudad) = GetColoniaCiudadByMatricula(solicitud.Username);

                solicitud.Celular = celular;
                solicitud.Telefono = telefono;
                solicitud.NombreColonia = colonia;
                solicitud.NombreCiudad = ciudad;

                // Parques: SOLO desde la tabla relacional; si no hay registros, dejar vacío
                // (La vista mostrará "No se han asignado parques")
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
                string sql = "SP_SetNombreArchivo";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idSegAdmin", idSegAdmin);
                    cmd.Parameters.AddWithValue("@matricula", matricula);
                    cmd.Parameters.AddWithValue("@campo", campo);
                    cmd.Parameters.AddWithValue("@nombreArchivo", nombreArchivo ?? (object)DBNull.Value);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                    res = 1;
                }
            }
            catch
            {
                res = 0;
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
            return res;
        }

        public int setSolicitud(Solicitud objsolicitud, int op, int? ids = null, int? idu = null)
        {
            int res = 0;
            try
            {
                conn.Open();

                if (op != 3 && objsolicitud == null)
                    throw new ArgumentNullException(nameof(objsolicitud), "La solicitud no puede ser nula para crear/actualizar.");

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

                // Verificar si existe la columna RequiereAyuda en dbo.Solicitud
                bool existeRequiereAyuda = false;
                using (var chk = new SqlCommand(
                    "SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Solicitud') AND name = 'RequiereAyuda'", conn))
                {
                    var val = chk.ExecuteScalar();
                    existeRequiereAyuda = val != null && val != DBNull.Value;
                }

                switch (op)
                {
                    case 1: // Crear solicitud
                        string sqlInsert = existeRequiereAyuda
                            ? @"INSERT INTO Solicitud (
             IdUsuario, IdEstado, IdNivel, RequiereAyuda, Preferencias, Fecha, IdPeriodo, IdAño,
             CV_español_ruta, CV_ingles_ruta, IdGrado, IdGrupo, 
             Constancia_IMSS_ruta, Observaciones, Matricula
         ) VALUES (
             @IdUsuario, @IdEstado, @IdNivel, @RequiereAyuda, @Preferencias, @Fecha, @IdPeriodo, @IdAño,
             @CV_español_ruta, @CV_ingles_ruta, @IdGrado, @IdGrupo,
             @Constancia_IMSS_ruta, @Observaciones, @Matricula
         ); SELECT SCOPE_IDENTITY();"
                            : @"INSERT INTO Solicitud (
             IdUsuario, IdEstado, IdNivel, Preferencias, Fecha, IdPeriodo, IdAño,
             CV_español_ruta, CV_ingles_ruta, IdGrado, IdGrupo, 
             Constancia_IMSS_ruta, Observaciones, Matricula
         ) VALUES (
             @IdUsuario, @IdEstado, @IdNivel, @Preferencias, @Fecha, @IdPeriodo, @IdAño,
             @CV_español_ruta, @CV_ingles_ruta, @IdGrado, @IdGrupo,
             @Constancia_IMSS_ruta, @Observaciones, @Matricula
         ); SELECT SCOPE_IDENTITY();";

                        using (SqlCommand cmdInsert = new SqlCommand(sqlInsert, conn))
                        {
                            cmdInsert.Parameters.AddWithValue("@IdUsuario", idu ?? 0);
                            cmdInsert.Parameters.AddWithValue("@IdEstado", objsolicitud.IdEstado ?? 1);
                            cmdInsert.Parameters.AddWithValue("@IdNivel", objsolicitud.IdNivel ?? 1);
                            if (existeRequiereAyuda)
                                cmdInsert.Parameters.AddWithValue("@RequiereAyuda", req);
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

                            object result = cmdInsert.ExecuteScalar();
                            if (result != null && int.TryParse(result.ToString(), out int idSolicitud))
                                res = idSolicitud;
                        }
                        break;

                    case 2:
                        string sqlUpdate = existeRequiereAyuda
                            ? @"UPDATE Solicitud SET 
             IdEstado = @IdEstado, 
             IdNivel = @IdNivel, 
             RequiereAyuda = @RequiereAyuda,
             Preferencias = @Preferencias,
             CV_español_ruta = @CV_español_ruta,
             CV_ingles_ruta = @CV_ingles_ruta,
             IdGrado = @IdGrado,
             IdGrupo = @IdGrupo,
             Constancia_IMSS_ruta = @Constancia_IMSS_ruta,
             Observaciones = @Observaciones,
             EstadoCVEspañol = @EstadoCVEspañol,
             EstadoCVIngles = @EstadoCVIngles,
             EstadoSeguroFacultativo = @EstadoSeguroFacultativo
         WHERE IdSolicitud = @IdSolicitud"
                            : @"UPDATE Solicitud SET 
             IdEstado = @IdEstado, 
             IdNivel = @IdNivel, 
             Preferencias = @Preferencias,
             CV_español_ruta = @CV_español_ruta,
             CV_ingles_ruta = @CV_ingles_ruta,
             IdGrado = @IdGrado,
             IdGrupo = @IdGrupo,
             Constancia_IMSS_ruta = @Constancia_IMSS_ruta,
             Observaciones = @Observaciones,
             EstadoCVEspañol = @EstadoCVEspañol,
             EstadoCVIngles = @EstadoCVIngles,
             EstadoSeguroFacultativo = @EstadoSeguroFacultativo
         WHERE IdSolicitud = @IdSolicitud";

                        using (SqlCommand cmdUpdate = new SqlCommand(sqlUpdate, conn))
                        {
                            cmdUpdate.Parameters.AddWithValue("@IdEstado", objsolicitud.IdEstado ?? 1);
                            cmdUpdate.Parameters.AddWithValue("@IdNivel", objsolicitud.IdNivel ?? 1);
                            if (existeRequiereAyuda)
                                cmdUpdate.Parameters.AddWithValue("@RequiereAyuda", req);
                            cmdUpdate.Parameters.AddWithValue("@Preferencias", objsolicitud.Preferencias ?? "");
                            cmdUpdate.Parameters.AddWithValue("@CV_español_ruta", objsolicitud.CV_español_ruta ?? "");
                            cmdUpdate.Parameters.AddWithValue("@CV_ingles_ruta", objsolicitud.CV_ingles_ruta ?? "");
                            cmdUpdate.Parameters.AddWithValue("@IdGrado", objsolicitud.IdGrado ?? 1);
                            cmdUpdate.Parameters.AddWithValue("@IdGrupo", objsolicitud.IdGrupo ?? 1);
                            cmdUpdate.Parameters.AddWithValue("@Constancia_IMSS_ruta", objsolicitud.Constancia_IMSS_ruta ?? "");
                            cmdUpdate.Parameters.AddWithValue("@Observaciones", objsolicitud.Observaciones ?? "");
                            cmdUpdate.Parameters.AddWithValue("@IdSolicitud", ids);
                            // para los estados de documentos
                            cmdUpdate.Parameters.AddWithValue("@EstadoCVEspañol", objsolicitud.EstadoCVEspañol.HasValue ? (object)objsolicitud.EstadoCVEspañol.Value : DBNull.Value);
                            cmdUpdate.Parameters.AddWithValue("@EstadoCVIngles", objsolicitud.EstadoCVIngles.HasValue ? (object)objsolicitud.EstadoCVIngles.Value : DBNull.Value);
                            cmdUpdate.Parameters.AddWithValue("@EstadoSeguroFacultativo", objsolicitud.EstadoSeguroFacultativo.HasValue ? (object)objsolicitud.EstadoSeguroFacultativo.Value : DBNull.Value);


                            cmdUpdate.ExecuteNonQuery();
                            res = ids ?? 0;
                        }
                        break;

                    case 3: // Eliminar
                        using (SqlCommand cmdDelete = new SqlCommand("DELETE FROM Solicitud WHERE IdSolicitud = @IdSolicitud", conn))
                        {
                            cmdDelete.Parameters.AddWithValue("@IdSolicitud", ids);
                            cmdDelete.ExecuteNonQuery();
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.Write(ex.Message);
                throw ex;
            }
            finally
            {
                conn.Close();
            }
            return res;
        }

        public List<IndexVM> GetIndex()
        {
            List<IndexVM> index = new List<IndexVM>();
            try
            {
                SqlCommand cmd = new SqlCommand("SP_GetCPAIndex", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                IndexVM indexvm;
                while (dr.Read())
                {
                    indexvm = new IndexVM();
                    indexvm.IdCPA = dr.GetInt32(0);
                    indexvm.Nombre = dr.GetString(1);
                    indexvm.area = dr.GetString(2);
                    indexvm.grado = dr.GetString(3);
                    indexvm.grupo = dr.GetString(4);
                    indexvm.turno = dr.GetString(5);
                    index.Add(indexvm);
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                //index = new List<IndexVM>();
            }
            finally
            {
                conn.Close();
            }
            return index;
        }

        public List<PDF> GetIndex2()
        {
            List<PDF> index = new List<PDF>();
            try
            {
                SqlCommand cmd = new SqlCommand("SP_GetCPA2", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                PDF indexvm;
                while (dr.Read())
                {
                    indexvm = new PDF();
                    indexvm.IdCPA = dr.GetInt32(0);
                    indexvm.Nombre = dr.GetString(1);
                    indexvm.area = dr.GetString(2);
                    indexvm.NombreEmpresa = dr.GetString(3);
                    indexvm.NombreEmpresario = dr.GetString(4);
                    indexvm.PuestoEmpresario = dr.GetString(5);
                    indexvm.grado = dr.GetString(6);
                    indexvm.grupo = dr.GetString(7);
                    indexvm.turno = dr.GetString(8);
                    indexvm.IdUsuario = dr.GetString(9);
                    indexvm.Celular = dr.GetString(10);
                    indexvm.Telefono = dr.GetString(11);
                    indexvm.NSS = dr.GetString(12);
                    indexvm.CURP = dr.GetString(13);
                    indexvm.CorreoElectronico = dr.GetString(14);
                    indexvm.descripcion = dr.GetString(15);
                    indexvm.descripcion2 = dr.GetString(16);
                    indexvm.DirectorNombre = dr.GetString(17);
                    indexvm.DirectorCarrera = dr.GetString(18);
                    index.Add(indexvm);
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                //index = new List<IndexVM>();
            }
            finally
            {
                conn.Close();
            }
            return index;
        }

        public List<IndexVM> GetCPADetails()
        {
            List<IndexVM> lista = new List<IndexVM>();
            try
            {
                SqlCommand cmd = new SqlCommand("SP_GetCPAIndex", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                IndexVM cpadetails;
                while (dr.Read())
                {
                    cpadetails = new IndexVM();
                    cpadetails.IdCPA = dr.GetInt32(0);
                    cpadetails.Nombre = dr.GetString(1);
                    cpadetails.area = dr.GetString(2);
                    cpadetails.grado = dr.GetString(3);
                    cpadetails.grupo = dr.GetString(4);
                    cpadetails.turno = dr.GetString(5);
                    lista.Add(cpadetails);
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                //index = new List<IndexVM>();
            }
            finally
            {
                conn.Close();
            }
            return lista;
        }

        public List<IndexVM> GetCPADetails(int Area)
        {
            List<IndexVM> lista = new List<IndexVM>();
            try
            {
                string sql = "SP_GetCPAIndex @idarea = " + Area;
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                IndexVM cpadetails;
                while (dr.Read())
                {
                    cpadetails = new IndexVM();
                    cpadetails.IdCPA = dr.GetInt32(0);
                    cpadetails.Nombre = dr.GetString(1);
                    cpadetails.area = dr.GetString(2);
                    cpadetails.grado = dr.GetString(3);
                    cpadetails.grupo = dr.GetString(4);
                    cpadetails.turno = dr.GetString(5);

                    lista.Add(cpadetails);
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                //index = new List<IndexVM>();
            }
            finally
            {
                conn.Close();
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
                string sql = "SPP_TI";
                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                TI cpadetails;
                while (dr.Read())
                {
                    cpadetails = new TI();
                    cpadetails.IdCPA = dr.GetInt32(0);
                    cpadetails.Nombre = dr.GetString(1);
                    cpadetails.area = dr.GetString(2);
                    cpadetails.NombreEmpresa = dr.GetString(3);
                    cpadetails.NombreEmpresario = dr.GetString(4);
                    cpadetails.PuestoEmpresario = dr.GetString(5);
                    cpadetails.grado = dr.GetString(6);
                    cpadetails.grupo = dr.GetString(7);
                    cpadetails.turno = dr.GetString(8);
                    cpadetails.IdUsuario = dr.GetString(9);
                    cpadetails.Celular = dr.GetString(10);
                    cpadetails.Telefono = dr.GetString(11);
                    cpadetails.NSS = dr.GetString(12);
                    cpadetails.CURP = dr.GetString(13);
                    cpadetails.CorreoElectronico = dr.GetString(14);
                    cpadetails.descripcion = dr.GetString(15);
                    cpadetails.descripcion2 = dr.GetString(16);
                    cpadetails.DirectorNombre = dr.GetString(17);
                    cpadetails.DirectorCarrera = dr.GetString(18);
                    cpadetails.periodo = dr.GetString(19);
                    cpadetails.año = dr.GetString(20);


                    lista.Add(cpadetails);
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                //index = new List<IndexVM>();
            }
            finally
            {
                conn.Close();
            }
            return lista;
        }

        public List<CPACarrera> GetCPACarrera(int idarea)
        {
            List<CPACarrera> lista = new List<CPACarrera>();
            try
            {
                string sql = "SPP_CPACarrera";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@idArea", idarea);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                CPACarrera cpadetails;
                while (dr.Read())
                {
                    cpadetails = new CPACarrera();
                    cpadetails.IdCPA = dr.GetInt32(0);
                    cpadetails.Nombre = dr.GetString(1);
                    cpadetails.area = dr.GetString(2);
                    cpadetails.NombreEmpresa = dr.GetString(3);
                    cpadetails.NombreEmpresario = dr.GetString(4);
                    cpadetails.PuestoEmpresario = dr.GetString(5);
                    cpadetails.grado = dr.GetString(6);
                    cpadetails.grupo = dr.GetString(7);
                    cpadetails.turno = dr.GetString(8);
                    cpadetails.IdUsuario = dr.GetString(9);
                    cpadetails.Celular = dr.GetString(10);
                    cpadetails.Telefono = dr.GetString(11);
                    cpadetails.NSS = dr.GetString(12);
                    cpadetails.CURP = dr.GetString(13);
                    cpadetails.CorreoElectronico = dr.GetString(14);
                    cpadetails.descripcion = dr.GetString(15);
                    cpadetails.descripcion2 = dr.GetString(16);
                    cpadetails.DirectorNombre = dr.GetString(17);
                    cpadetails.DirectorCarrera = dr.GetString(18);
                    cpadetails.periodo = dr.GetString(19);
                    cpadetails.año = dr.GetString(20);


                    lista.Add(cpadetails);
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                //index = new List<IndexVM>();
            }
            finally
            {
                conn.Close();
            }
            return lista;
        }

        public List<TI> GetHistTI(int ida, int idp)
        {
            List<TI> lista = new List<TI>();
            try
            {
                string sql = "SP_HistorialCPA_TI";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@idperiodo", idp);
                cmd.Parameters.AddWithValue("@idaño", ida);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                TI cpadetails;
                while (dr.Read())
                {
                    cpadetails = new TI();
                    cpadetails.IdCPA = dr.GetInt32(0);
                    cpadetails.Nombre = dr.GetString(1);
                    cpadetails.area = dr.GetString(2);
                    cpadetails.NombreEmpresa = dr.GetString(3);
                    cpadetails.NombreEmpresario = dr.GetString(4);
                    cpadetails.PuestoEmpresario = dr.GetString(5);
                    cpadetails.grado = dr.GetString(6);
                    cpadetails.grupo = dr.GetString(7);
                    cpadetails.turno = dr.GetString(8);
                    cpadetails.IdUsuario = dr.GetString(9);
                    cpadetails.Celular = dr.GetString(10);
                    cpadetails.Telefono = dr.GetString(11);
                    cpadetails.NSS = dr.GetString(12);
                    cpadetails.CURP = dr.GetString(13);
                    cpadetails.CorreoElectronico = dr.GetString(14);
                    cpadetails.descripcion = dr.GetString(15);
                    cpadetails.descripcion2 = dr.GetString(16);
                    cpadetails.DirectorNombre = dr.GetString(17);
                    cpadetails.DirectorCarrera = dr.GetString(18);
                    cpadetails.periodo = dr.GetString(19);
                    cpadetails.año = dr.GetString(20);


                    lista.Add(cpadetails);
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                //index = new List<IndexVM>();
            }
            finally
            {
                conn.Close();
            }
            return lista;
        }

        public List<CPACarrera> GetHistCPACarrera(int idarea, int? ida, int? idp)
        {
            List<CPACarrera> lista = new List<CPACarrera>();
            try
            {
                string sql = "SP_HistorialCPA_Carrera";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@idarea", idarea);
                cmd.Parameters.AddWithValue("@idperiodo", idp);
                cmd.Parameters.AddWithValue("@idaño", ida);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                CPACarrera cpadetails;
                while (dr.Read())
                {
                    cpadetails = new CPACarrera();
                    cpadetails.IdCPA = dr.GetInt32(0);
                    cpadetails.Nombre = dr.GetString(1);
                    cpadetails.area = dr.GetString(2);
                    cpadetails.NombreEmpresa = dr.GetString(3);
                    cpadetails.NombreEmpresario = dr.GetString(4);
                    cpadetails.PuestoEmpresario = dr.GetString(5);
                    cpadetails.grado = dr.GetString(6);
                    cpadetails.grupo = dr.GetString(7);
                    cpadetails.turno = dr.GetString(8);
                    cpadetails.IdUsuario = dr.GetString(9);
                    cpadetails.Celular = dr.GetString(10);
                    cpadetails.Telefono = dr.GetString(11);
                    cpadetails.NSS = dr.GetString(12);
                    cpadetails.CURP = dr.GetString(13);
                    cpadetails.CorreoElectronico = dr.GetString(14);
                    cpadetails.descripcion = dr.GetString(15);
                    cpadetails.descripcion2 = dr.GetString(16);
                    cpadetails.DirectorNombre = dr.GetString(17);
                    cpadetails.DirectorCarrera = dr.GetString(18);
                    cpadetails.periodo = dr.GetString(19);
                    cpadetails.año = dr.GetString(20);


                    lista.Add(cpadetails);
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                //index = new List<IndexVM>();
            }
            finally
            {
                conn.Close();
            }
            return lista;
        }

        public List<PRO> GetHistPRO(int ida, int idp)
        {
            List<PRO> lista = new List<PRO>();
            try
            {
                string sql = "SP_HistorialCPA_PRO";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@idperiodo", idp);
                cmd.Parameters.AddWithValue("@idaño", ida);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                PRO cpadetails;
                while (dr.Read())
                {
                    cpadetails = new PRO();
                    cpadetails.IdCPA = dr.GetInt32(0);
                    cpadetails.Nombre = dr.GetString(1);
                    cpadetails.area = dr.GetString(2);
                    cpadetails.NombreEmpresa = dr.GetString(3);
                    cpadetails.NombreEmpresario = dr.GetString(4);
                    cpadetails.PuestoEmpresario = dr.GetString(5);
                    cpadetails.grado = dr.GetString(6);
                    cpadetails.grupo = dr.GetString(7);
                    cpadetails.turno = dr.GetString(8);
                    cpadetails.IdUsuario = dr.GetString(9);
                    cpadetails.Celular = dr.GetString(10);
                    cpadetails.Telefono = dr.GetString(11);
                    cpadetails.NSS = dr.GetString(12);
                    cpadetails.CURP = dr.GetString(13);
                    cpadetails.CorreoElectronico = dr.GetString(14);
                    cpadetails.descripcion = dr.GetString(15);
                    cpadetails.descripcion2 = dr.GetString(16);
                    cpadetails.DirectorNombre = dr.GetString(17);
                    cpadetails.DirectorCarrera = dr.GetString(18);
                    cpadetails.periodo = dr.GetString(19);
                    cpadetails.año = dr.GetString(20);


                    lista.Add(cpadetails);
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                //index = new List<IndexVM>();
            }
            finally
            {
                conn.Close();
            }
            return lista;
        }
        public List<MAN> GetHistMAN(int ida, int idp)
        {
            List<MAN> lista = new List<MAN>();
            try
            {
                string sql = "SP_HistorialCPA_MAN";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@idperiodo", idp);
                cmd.Parameters.AddWithValue("@idaño", ida);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                MAN cpadetails;
                while (dr.Read())
                {
                    cpadetails = new MAN();
                    cpadetails.IdCPA = dr.GetInt32(0);
                    cpadetails.Nombre = dr.GetString(1);
                    cpadetails.area = dr.GetString(2);
                    cpadetails.NombreEmpresa = dr.GetString(3);
                    cpadetails.NombreEmpresario = dr.GetString(4);
                    cpadetails.PuestoEmpresario = dr.GetString(5);
                    cpadetails.grado = dr.GetString(6);
                    cpadetails.grupo = dr.GetString(7);
                    cpadetails.turno = dr.GetString(8);
                    cpadetails.IdUsuario = dr.GetString(9);
                    cpadetails.Celular = dr.GetString(10);
                    cpadetails.Telefono = dr.GetString(11);
                    cpadetails.NSS = dr.GetString(12);
                    cpadetails.CURP = dr.GetString(13);
                    cpadetails.CorreoElectronico = dr.GetString(14);
                    cpadetails.descripcion = dr.GetString(15);
                    cpadetails.descripcion2 = dr.GetString(16);
                    cpadetails.DirectorNombre = dr.GetString(17);
                    cpadetails.DirectorCarrera = dr.GetString(18);
                    cpadetails.periodo = dr.GetString(19);
                    cpadetails.año = dr.GetString(20);


                    lista.Add(cpadetails);
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                //index = new List<IndexVM>();
            }
            finally
            {
                conn.Close();
            }
            return lista;
        }
        public List<Administracion> GetHistADMIN(int ida, int idp)
        {
            List<Administracion> lista = new List<Administracion>();
            try
            {
                string sql = "SP_HistorialCPA_ADMIN";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@idperiodo", idp);
                cmd.Parameters.AddWithValue("@idaño", ida);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                Administracion cpadetails;
                while (dr.Read())
                {
                    cpadetails = new Administracion();
                    cpadetails.IdCPA = dr.GetInt32(0);
                    cpadetails.Nombre = dr.GetString(1);
                    cpadetails.area = dr.GetString(2);
                    cpadetails.NombreEmpresa = dr.GetString(3);
                    cpadetails.NombreEmpresario = dr.GetString(4);
                    cpadetails.PuestoEmpresario = dr.GetString(5);
                    cpadetails.grado = dr.GetString(6);
                    cpadetails.grupo = dr.GetString(7);
                    cpadetails.turno = dr.GetString(8);
                    cpadetails.IdUsuario = dr.GetString(9);
                    cpadetails.Celular = dr.GetString(10);
                    cpadetails.Telefono = dr.GetString(11);
                    cpadetails.NSS = dr.GetString(12);
                    cpadetails.CURP = dr.GetString(13);
                    cpadetails.CorreoElectronico = dr.GetString(14);
                    cpadetails.descripcion = dr.GetString(15);
                    cpadetails.descripcion2 = dr.GetString(16);
                    cpadetails.DirectorNombre = dr.GetString(17);
                    cpadetails.DirectorCarrera = dr.GetString(18);
                    cpadetails.periodo = dr.GetString(19);
                    cpadetails.año = dr.GetString(20);


                    lista.Add(cpadetails);
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                //index = new List<IndexVM>();
            }
            finally
            {
                conn.Close();
            }
            return lista;
        }
        public List<ENE_MECA> GetHistENEMECA(int ida, int idp)
        {
            List<ENE_MECA> lista = new List<ENE_MECA>();
            try
            {
                string sql = "SP_HistorialCPA_ENEMECA";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@idperiodo", idp);
                cmd.Parameters.AddWithValue("@idaño", ida);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                ENE_MECA cpadetails;
                while (dr.Read())
                {
                    cpadetails = new ENE_MECA();
                    cpadetails.IdCPA = dr.GetInt32(0);
                    cpadetails.Nombre = dr.GetString(1);
                    cpadetails.area = dr.GetString(2);
                    cpadetails.NombreEmpresa = dr.GetString(3);
                    cpadetails.NombreEmpresario = dr.GetString(4);
                    cpadetails.PuestoEmpresario = dr.GetString(5);
                    cpadetails.grado = dr.GetString(6);
                    cpadetails.grupo = dr.GetString(7);
                    cpadetails.turno = dr.GetString(8);
                    cpadetails.IdUsuario = dr.GetString(9);
                    cpadetails.Celular = dr.GetString(10);
                    cpadetails.Telefono = dr.GetString(11);
                    cpadetails.NSS = dr.GetString(12);
                    cpadetails.CURP = dr.GetString(13);
                    cpadetails.CorreoElectronico = dr.GetString(14);
                    cpadetails.descripcion = dr.GetString(15);
                    cpadetails.descripcion2 = dr.GetString(16);
                    cpadetails.DirectorNombre = dr.GetString(17);
                    cpadetails.DirectorCarrera = dr.GetString(18);
                    cpadetails.periodo = dr.GetString(19);
                    cpadetails.año = dr.GetString(20);


                    lista.Add(cpadetails);
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                //index = new List<IndexVM>();
            }
            finally
            {
                conn.Close();
            }
            return lista;
        }
        public List<Mecatronica> GetHistMecatronica(int ida, int idp)
        {
            List<Mecatronica> lista = new List<Mecatronica>();
            try
            {
                string sql = "SP_HistorialCPA_Mecatronica";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@idperiodo", idp);
                cmd.Parameters.AddWithValue("@idaño", ida);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                Mecatronica cpadetails;
                while (dr.Read())
                {
                    cpadetails = new Mecatronica();
                    cpadetails.IdCPA = dr.GetInt32(0);
                    cpadetails.Nombre = dr.GetString(1);
                    cpadetails.area = dr.GetString(2);
                    cpadetails.NombreEmpresa = dr.GetString(3);
                    cpadetails.NombreEmpresario = dr.GetString(4);
                    cpadetails.PuestoEmpresario = dr.GetString(5);
                    cpadetails.grado = dr.GetString(6);
                    cpadetails.grupo = dr.GetString(7);
                    cpadetails.turno = dr.GetString(8);
                    cpadetails.IdUsuario = dr.GetString(9);
                    cpadetails.Celular = dr.GetString(10);
                    cpadetails.Telefono = dr.GetString(11);
                    cpadetails.NSS = dr.GetString(12);
                    cpadetails.CURP = dr.GetString(13);
                    cpadetails.CorreoElectronico = dr.GetString(14);
                    cpadetails.descripcion = dr.GetString(15);
                    cpadetails.descripcion2 = dr.GetString(16);
                    cpadetails.DirectorNombre = dr.GetString(17);
                    cpadetails.DirectorCarrera = dr.GetString(18);
                    cpadetails.periodo = dr.GetString(19);
                    cpadetails.año = dr.GetString(20);


                    lista.Add(cpadetails);
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                //index = new List<IndexVM>();
            }
            finally
            {
                conn.Close();
            }
            return lista;
        }
        public List<Administracion> GetADMI()
        {
            List<Administracion> lista = new List<Administracion>();
            try
            {
                SqlCommand cmd = new SqlCommand("SPP_ADMIN", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                Administracion cpadetails;
                while (dr.Read())
                {
                    cpadetails = new Administracion();
                    cpadetails.IdCPA = dr.GetInt32(0);
                    cpadetails.Nombre = dr.GetString(1);
                    cpadetails.area = dr.GetString(2);
                    cpadetails.NombreEmpresa = dr.GetString(3);
                    cpadetails.NombreEmpresario = dr.GetString(4);
                    cpadetails.PuestoEmpresario = dr.GetString(5);
                    cpadetails.grado = dr.GetString(6);
                    cpadetails.grupo = dr.GetString(7);
                    cpadetails.turno = dr.GetString(8);
                    cpadetails.IdUsuario = dr.GetString(9);
                    cpadetails.Celular = dr.GetString(10);
                    cpadetails.Telefono = dr.GetString(11);
                    cpadetails.NSS = dr.GetString(12);
                    cpadetails.CURP = dr.GetString(13);
                    cpadetails.CorreoElectronico = dr.GetString(14);
                    cpadetails.descripcion = dr.GetString(15);
                    cpadetails.descripcion2 = dr.GetString(16);
                    cpadetails.DirectorNombre = dr.GetString(17);
                    cpadetails.DirectorCarrera = dr.GetString(18);
                    cpadetails.periodo = dr.GetString(19);
                    cpadetails.año = dr.GetString(20);
                    lista.Add(cpadetails);
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                //index = new List<IndexVM>();
            }
            finally
            {
                conn.Close();
            }
            return lista;
        }

        public List<ENE_MECA> GetENER_MECA()
        {
            List<ENE_MECA> lista = new List<ENE_MECA>();
            try
            {
                SqlCommand cmd = new SqlCommand("SPP_ENER_MECA", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                ENE_MECA cpadetails;
                while (dr.Read())
                {
                    cpadetails = new ENE_MECA();
                    cpadetails.IdCPA = dr.GetInt32(0);
                    cpadetails.Nombre = dr.GetString(1);
                    cpadetails.area = dr.GetString(2);
                    cpadetails.NombreEmpresa = dr.GetString(3);
                    cpadetails.NombreEmpresario = dr.GetString(4);
                    cpadetails.PuestoEmpresario = dr.GetString(5);
                    cpadetails.grado = dr.GetString(6);
                    cpadetails.grupo = dr.GetString(7);
                    cpadetails.turno = dr.GetString(8);
                    cpadetails.IdUsuario = dr.GetString(9);
                    cpadetails.Celular = dr.GetString(10);
                    cpadetails.Telefono = dr.GetString(11);
                    cpadetails.NSS = dr.GetString(12);
                    cpadetails.CURP = dr.GetString(13);
                    cpadetails.CorreoElectronico = dr.GetString(14);
                    cpadetails.descripcion = dr.GetString(15);
                    cpadetails.descripcion2 = dr.GetString(16);
                    cpadetails.DirectorNombre = dr.GetString(17);
                    cpadetails.DirectorCarrera = dr.GetString(18);
                    cpadetails.periodo = dr.GetString(19);
                    cpadetails.año = dr.GetString(20);
                    lista.Add(cpadetails);
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                //index = new List<IndexVM>();
            }
            finally
            {
                conn.Close();
            }
            return lista;
        }

        public List<Mecatronica> GetMecatronica()
        {
            List<Mecatronica> lista = new List<Mecatronica>();
            try
            {
                SqlCommand cmd = new SqlCommand("SPP_Mecatronica", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                Mecatronica cpadetails;
                while (dr.Read())
                {
                    cpadetails = new Mecatronica();
                    cpadetails.IdCPA = dr.GetInt32(0);
                    cpadetails.Nombre = dr.GetString(1);
                    cpadetails.area = dr.GetString(2);
                    cpadetails.NombreEmpresa = dr.GetString(3);
                    cpadetails.NombreEmpresario = dr.GetString(4);
                    cpadetails.PuestoEmpresario = dr.GetString(5);
                    cpadetails.grado = dr.GetString(6);
                    cpadetails.grupo = dr.GetString(7);
                    cpadetails.turno = dr.GetString(8);
                    cpadetails.IdUsuario = dr.GetString(9);
                    cpadetails.Celular = dr.GetString(10);
                    cpadetails.Telefono = dr.GetString(11);
                    cpadetails.NSS = dr.GetString(12);
                    cpadetails.CURP = dr.GetString(13);
                    cpadetails.CorreoElectronico = dr.GetString(14);
                    cpadetails.descripcion = dr.GetString(15);
                    cpadetails.descripcion2 = dr.GetString(16);
                    cpadetails.DirectorNombre = dr.GetString(17);
                    cpadetails.DirectorCarrera = dr.GetString(18);
                    cpadetails.periodo = dr.GetString(19);
                    cpadetails.año = dr.GetString(20);
                    lista.Add(cpadetails);
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                //index = new List<IndexVM>();
            }
            finally
            {
                conn.Close();
            }
            return lista;
        }

        public List<MAN> GetMAN()
        {
            List<MAN> lista = new List<MAN>();
            try
            {
                SqlCommand cmd = new SqlCommand("SPP_MAN", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                MAN cpadetails;
                while (dr.Read())
                {
                    cpadetails = new MAN();
                    cpadetails.IdCPA = dr.GetInt32(0);
                    cpadetails.Nombre = dr.GetString(1);
                    cpadetails.area = dr.GetString(2);
                    cpadetails.NombreEmpresa = dr.GetString(3);
                    cpadetails.NombreEmpresario = dr.GetString(4);
                    cpadetails.PuestoEmpresario = dr.GetString(5);
                    cpadetails.grado = dr.GetString(6);
                    cpadetails.grupo = dr.GetString(7);
                    cpadetails.turno = dr.GetString(8);
                    cpadetails.IdUsuario = dr.GetString(9);
                    cpadetails.Celular = dr.GetString(10);
                    cpadetails.Telefono = dr.GetString(11);
                    cpadetails.NSS = dr.GetString(12);
                    cpadetails.CURP = dr.GetString(13);
                    cpadetails.CorreoElectronico = dr.GetString(14);
                    cpadetails.descripcion = dr.GetString(15);
                    cpadetails.descripcion2 = dr.GetString(16);
                    cpadetails.DirectorNombre = dr.GetString(17);
                    cpadetails.DirectorCarrera = dr.GetString(18);
                    cpadetails.periodo = dr.GetString(19);
                    cpadetails.año = dr.GetString(20);
                    lista.Add(cpadetails);
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                //index = new List<IndexVM>();
            }
            finally
            {
                conn.Close();
            }
            return lista;
        }

        public List<PRO> GetPRO()
        {
            List<PRO> lista = new List<PRO>();
            try
            {
                SqlCommand cmd = new SqlCommand("SPP_PRO", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                PRO cpadetails;
                while (dr.Read())
                {
                    cpadetails = new PRO();
                    cpadetails.IdCPA = dr.GetInt32(0);
                    cpadetails.Nombre = dr.GetString(1);
                    cpadetails.area = dr.GetString(2);
                    cpadetails.NombreEmpresa = dr.GetString(3);
                    cpadetails.NombreEmpresario = dr.GetString(4);
                    cpadetails.PuestoEmpresario = dr.GetString(5);
                    cpadetails.grado = dr.GetString(6);
                    cpadetails.grupo = dr.GetString(7);
                    cpadetails.turno = dr.GetString(8);
                    cpadetails.IdUsuario = dr.GetString(9);
                    cpadetails.Celular = dr.GetString(10);
                    cpadetails.Telefono = dr.GetString(11);
                    cpadetails.NSS = dr.GetString(12);
                    cpadetails.CURP = dr.GetString(13);
                    cpadetails.CorreoElectronico = dr.GetString(14);
                    cpadetails.descripcion = dr.GetString(15);
                    cpadetails.descripcion2 = dr.GetString(16);
                    cpadetails.DirectorNombre = dr.GetString(17);
                    cpadetails.DirectorCarrera = dr.GetString(18);
                    cpadetails.periodo = dr.GetString(19);
                    cpadetails.año = dr.GetString(20);
                    lista.Add(cpadetails);
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                //index = new List<IndexVM>();
            }
            finally
            {
                conn.Close();
            }
            return lista;
        }

        public List<CPA> GetCPA()
        {
            List<CPA> lista = new List<CPA>();
            try
            {
                SqlCommand cmd = new SqlCommand("SP_GetCPA", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                CPA cpa;
                while (dr.Read())
                {
                    cpa = new CPA();
                    cpa.IdCPA = dr.GetInt32(0);
                    cpa.Nombre = dr.GetString(1);
                    cpa.IdArea = dr.GetInt32(2);
                    cpa.NombreEmpresa = dr.GetString(3);
                    cpa.NombreEmpresario = dr.GetString(4);
                    cpa.PuestoEmpresario = dr.GetString(5);
                    cpa.IdGrado = dr.GetInt32(6);
                    cpa.IdGrupo = dr.GetInt32(7);
                    cpa.IdTurno = dr.GetInt32(8);
                    cpa.IdUsuario = dr.GetString(9);
                    cpa.Celular = dr.GetString(10);
                    cpa.Telefono = dr.GetString(11);
                    cpa.NSS = dr.GetString(12);
                    cpa.CURP = dr.GetString(13);
                    cpa.CorreoElectronico = dr.GetString(14);
                    cpa.IdPeriodo = dr.GetInt32(15);
                    cpa.IdAño = dr.GetInt32(16);
                    lista.Add(cpa);
                    cpa = null;
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                //index = new List<IndexVM>();
            }
            finally
            {
                conn.Close();
            }
            return lista;
        }

        public List<CPA> GetHistCPA(int ida, int idp)
        {
            List<CPA> lista = new List<CPA>();
            try
            {
                SqlCommand cmd = new SqlCommand("SP_GetHistCPA", conn);
                cmd.Parameters.AddWithValue("@ida", ida);
                cmd.Parameters.AddWithValue("@idp", idp);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                CPA cpa;
                while (dr.Read())
                {
                    cpa = new CPA();
                    cpa.IdCPA = dr.GetInt32(0);
                    cpa.Nombre = dr.GetString(1);
                    cpa.IdArea = dr.GetInt32(2);
                    cpa.NombreEmpresa = dr.GetString(3);
                    cpa.NombreEmpresario = dr.GetString(4);
                    cpa.PuestoEmpresario = dr.GetString(5);
                    cpa.IdGrado = dr.GetInt32(6);
                    cpa.IdGrupo = dr.GetInt32(7);
                    cpa.IdTurno = dr.GetInt32(8);
                    cpa.IdUsuario = dr.GetString(9);
                    cpa.Celular = dr.GetString(10);
                    cpa.Telefono = dr.GetString(11);
                    cpa.NSS = dr.GetString(12);
                    cpa.CURP = dr.GetString(13);
                    cpa.CorreoElectronico = dr.GetString(14);
                    cpa.IdPeriodo = dr.GetInt32(15);
                    cpa.IdAño = dr.GetInt32(16);
                    lista.Add(cpa);
                    cpa = null;
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                //index = new List<IndexVM>();
            }
            finally
            {
                conn.Close();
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
                string sql = "SP_SetPerfil";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idp", perfil.IdPerfil);
                cmd.Parameters.AddWithValue("@nombre", perfil.perfil);
                cmd.Parameters.AddWithValue("@des", perfil.Descripcion);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
                res = 1;

            }
            catch (Exception ex)
            {
                res = 0;
            }
            return res;
        }

        public List<Perfil> GetPerfiles()
        {
            List<Perfil> lista = new List<Perfil>();
            try
            {
                SqlCommand cmd = new SqlCommand("SP_GetPerfil", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                Perfil perfil;
                while (dr.Read())
                {
                    perfil = new Perfil();
                    perfil.IdPerfil = dr.GetInt32(0); // Convert.ToInt32(dr["IdUsuario"])
                    perfil.perfil = dr.GetString(1);
                    perfil.Descripcion = dr.GetString(2);
                    lista.Add(perfil);
                    perfil = null;
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                lista = new List<Perfil>();
            }
            return lista;
        }

        public int SetGrados(Grado grado, int opcion)
        {
            int res = 0;
            try
            {
                string sql = "SP_SetGrado";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idgrado", grado.IdGrado);
                cmd.Parameters.AddWithValue("@grado", grado.grado);
                cmd.Parameters.AddWithValue("@op", opcion);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
                res = 1;
            }
            catch (Exception ex)
            {
                res = 0;
            }
            return res;
        }

        public List<Grado> GetGrados()
        {
            List<Grado> lista = new List<Grado>();
            try
            {
                SqlCommand cmd = new SqlCommand("SP_GetGrado", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                Grado grado;
                while (dr.Read())
                {
                    grado = new Grado();
                    grado.IdGrado = dr.GetInt32(0); // Convert.ToInt32(dr["IdUsuario"])
                    grado.grado = dr.GetString(1);
                    lista.Add(grado);
                    grado = null;
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                lista = new List<Grado>();
            }
            return lista;
        }
        public int SetGrupos(Grupo grupo, int opcion)
        {
            int res = 0;
            try
            {
                string sql = "SP_SetGrupo";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idg", grupo.IdGrupo);
                cmd.Parameters.AddWithValue("@nombre", grupo.grupo);
                cmd.Parameters.AddWithValue("@op", opcion);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
                res = 1;
            }
            catch (Exception ex)
            {
                res = 0;
            }
            return res;
        }

        public List<Grupo> GetGrupos()
        {
            List<Grupo> lista = new List<Grupo>();
            try
            {
                SqlCommand cmd = new SqlCommand("SP_GetGrupo", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                Grupo grupo;
                while (dr.Read())
                {
                    grupo = new Grupo();
                    grupo.IdGrupo = dr.GetInt32(0); // Convert.ToInt32(dr["IdUsuario"])
                    grupo.grupo = dr.GetString(1);
                    lista.Add(grupo);
                    grupo = null;
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                lista = new List<Grupo>();
            }
            return lista;
        }

        public int SetTurnos(Turno turno, int opcion)
        {
            int res = 0;
            try
            {
                string sql = "SP_SetTurno";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idt", turno.IdTurno);
                cmd.Parameters.AddWithValue("@turno", turno.turno);
                cmd.Parameters.AddWithValue("@op", opcion);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
                res = 1;
            }
            catch (Exception ex)
            {
                res = 0;
            }
            return res;
        }

        public List<Turno> GetTurnos()
        {
            List<Turno> lista = new List<Turno>();
            try
            {
                SqlCommand cmd = new SqlCommand("SP_GetTurno", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                Turno turno;
                while (dr.Read())
                {
                    turno = new Turno();
                    turno.IdTurno = dr.GetInt32(0); // Convert.ToInt32(dr["IdUsuario"])
                    turno.turno = dr.GetString(1);
                    lista.Add(turno);
                    turno = null;
                }
            }
            catch (Exception ex)
            {
                lista = new List<Turno>();
            }
            finally
            {
                conn.Close();
            }
            return lista;
        }

        public int SetAreas(Area area, int opcion)
        {
            int res = 0;
            try
            {
                string sql = "SP_SetArea";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@nombre", area.nombre);
                cmd.Parameters.AddWithValue("@descripcion", area.Descripcion);
                cmd.Parameters.AddWithValue("@descripcion", area.Descripcion);
                cmd.Parameters.AddWithValue("@descripcion2", area.Descripcion2);
                cmd.Parameters.AddWithValue("@director", area.Director);
                cmd.Parameters.AddWithValue("@directorCarrera", area.DirectorCarrera);
                cmd.Parameters.AddWithValue("@op", opcion);
                conn.Open();
                cmd.ExecuteNonQuery();
                res = 1;
            }
            catch (Exception ex)
            {
                res = 0;
            }
            finally
            {
                conn.Close();
            }
            return res;
        }

        public List<Area> GetAreas()
        {
            List<Area> lista = new List<Area>();
            try
            {
                SqlCommand cmd = new SqlCommand("SP_GetArea", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                Area area;
                while (dr.Read())
                {
                    area = new Area();
                    area.IdArea = dr.GetInt32(0);
                    area.nombre = dr.GetString(1);
                    area.Descripcion = dr.GetString(2);
                    area.Descripcion2 = dr.GetString(3);
                    area.Director = dr.GetString(4);
                    area.DirectorCarrera = dr.GetString(5);
                    area.Carrera = dr.GetString(6);
                    lista.Add(area);
                    area = null;
                }
            }
            catch (Exception ex)
            {
                lista = new List<Area>();
            }
            finally
            {
                conn.Close();
            }
            return lista;
        }

        public int SetPeriodo(Periodos periodo, int opcion)
        {
            int res = 0;
            try
            {
                string sql = "SP_SetPeriodo";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idp", periodo.IdPeriodo);
                cmd.Parameters.AddWithValue("@periodo", periodo.Periodo);
                cmd.Parameters.AddWithValue("@op", opcion);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
                res = 1;
            }
            catch (Exception ex)
            {
                res = 0;
            }
            return res;
        }

        public List<Periodos> GetPeriodo()
        {
            List<Periodos> lista = new List<Periodos>();
            try
            {
                SqlCommand cmd = new SqlCommand("SP_GetPeriodo", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                Periodos periodo;
                while (dr.Read())
                {
                    periodo = new Periodos();
                    periodo.IdPeriodo = dr.GetInt32(0); // Convert.ToInt32(dr["IdUsuario"])
                    periodo.Periodo = dr.GetString(1);
                    lista.Add(periodo);
                    periodo = null;
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                lista = new List<Periodos>();
            }
            return lista;
        }

        public int SetAño(Años año, int opcion)
        {
            int res = 0;
            try
            {
                string sql = "SP_SetAño";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idaño", año.IdAño);
                cmd.Parameters.AddWithValue("@año", año.Año);
                cmd.Parameters.AddWithValue("@op", opcion);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
                res = 1;
            }
            catch (Exception ex)
            {
                res = 0;
            }
            return res;
        }

        public List<Años> GetAño()
        {
            List<Años> lista = new List<Años>();
            try
            {
                SqlCommand cmd = new SqlCommand("SP_GetAño", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                Años periodo;
                while (dr.Read())
                {
                    periodo = new Años();
                    periodo.IdAño = dr.GetInt32(0); // Convert.ToInt32(dr["IdUsuario"])
                    periodo.Año = dr.GetString(1);
                    lista.Add(periodo);
                    periodo = null;
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                lista = new List<Años>();
            }
            return lista;
        }
        public int SetUsuarios(Usuario usuario, int opcion)
        {
            int res = 0;
            try
            {
                string sql = "SP_SetUsuario";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idu", usuario.IdUsuario);
                cmd.Parameters.AddWithValue("@idp", usuario.IdPerfil);
                cmd.Parameters.AddWithValue("@nombre", usuario.Nombre);
                cmd.Parameters.AddWithValue("@paterno", usuario.Paterno);
                cmd.Parameters.AddWithValue("@materno", usuario.Materno);
                cmd.Parameters.AddWithValue("@username", usuario.Username);
                cmd.Parameters.AddWithValue("@contra", usuario.Contraseña);
                cmd.Parameters.AddWithValue("@correo", usuario.CorreoElectronico);
                cmd.Parameters.AddWithValue("@ida", usuario.IdArea);
                cmd.Parameters.AddWithValue("@microsoftIdentifier", usuario.MicrosoftIdentifier ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@op", opcion);
                conn.Open();
                cmd.ExecuteNonQuery();
                res = 1;
            }
            catch (Exception ex)
            {
                res = 0;
            }
            finally
            {
                conn.Close();
            }
            return res;
        }

        public bool DeshabilitarUsuarioPorAsesor(string correo, int idPerfil, int idArea)
        {
            try
            {
                var usuario = GetAllUsuarios().FirstOrDefault(u =>
                    u.CorreoElectronico != null &&
                    u.CorreoElectronico.Trim().ToLower() == correo.Trim().ToLower() &&
                    u.IdPerfil == idPerfil &&
                    u.IdArea == idArea
                );
                if (usuario == null)
                    return false;

                string sql = "UPDATE Usuario1 SET Estado = 0 WHERE IdUsuario = @idUsuario";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@idUsuario", usuario.IdUsuario);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }
                return true;
            }
            catch
            {
                if (conn.State == System.Data.ConnectionState.Open)
                    conn.Close();
                return false;
            }
        }

        public int SetCPA2(CPA cpa, int opcion)
        {
            int res = 0;
            try
            {
                string variable = (string)System.Web.HttpContext.Current.Session["Mat"];
                string correo = (string)System.Web.HttpContext.Current.Session["Correo"];
                string sql = "SP_SetCPA";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idcpa", cpa.IdCPA);
                cmd.Parameters.AddWithValue("@nombre", cpa.Nombre);
                cmd.Parameters.AddWithValue("@idarea", cpa.IdArea);
                cmd.Parameters.AddWithValue("@nombreempresa", cpa.NombreEmpresa);
                cmd.Parameters.AddWithValue("@nombreempresario", cpa.NombreEmpresario);
                cmd.Parameters.AddWithValue("@puestoempresario", cpa.PuestoEmpresario);
                cmd.Parameters.AddWithValue("@idgrado", cpa.IdGrado);
                cmd.Parameters.AddWithValue("@idgrupo", cpa.IdGrupo);
                cmd.Parameters.AddWithValue("@idturno", cpa.IdTurno);
                cmd.Parameters.AddWithValue("@idusuario", cpa.IdUsuario);
                cmd.Parameters.AddWithValue("@celular", cpa.Celular);
                cmd.Parameters.AddWithValue("@telefono", cpa.Telefono);
                cmd.Parameters.AddWithValue("@nss", cpa.NSS);
                cmd.Parameters.AddWithValue("@curp", cpa.CURP);
                cmd.Parameters.AddWithValue("@correoelectronico", cpa.CorreoElectronico);
                cmd.Parameters.AddWithValue("@periodo", cpa.IdPeriodo);
                cmd.Parameters.AddWithValue("@año", cpa.IdAño);
                cmd.Parameters.AddWithValue("@op", opcion);
                conn.Open();
                cmd.ExecuteNonQuery();
                res = 1;
            }
            catch (Exception ex)
            {
                res = 0;
            }
            finally
            {
                conn.Close();
            }
            return res;
        }

        public List<Usuario> GetUsuarios2()
        {
            List<Usuario> lista = new List<Usuario>();
            try
            {
                string correo = (string)System.Web.HttpContext.Current.Session["Mat"];
                SqlCommand cmd = new SqlCommand("SP_GetUsuario2", conn);
                cmd.Parameters.AddWithValue("@idusuario", correo);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                Usuario usuario;
                while (dr.Read())
                {
                    usuario = new Usuario();
                    //usuario.Nombre = dr.GetString(0); 
                    usuario.IdUsuario = dr.GetInt32(0);
                    usuario.IdPerfil = dr.GetInt32(1);
                    usuario.Nombre = dr.GetString(2);
                    usuario.Paterno = dr.GetString(3);
                    usuario.Materno = dr.GetString(4);
                    usuario.Username = dr.GetString(5);
                    usuario.CorreoElectronico = dr.GetString(7);
                    //usuario.Area = dr.GetInt32(8);

                    lista.Add(usuario);
                    usuario = null;
                }
            }
            catch (Exception ex)
            {
                lista = new List<Usuario>();
            }
            finally
            {
                conn.Close();
            }
            return lista;
        }

        public List<Usuario> GetUsuarios()
        {
            List<Usuario> lista = new List<Usuario>();
            try
            {
                SqlCommand cmd = new SqlCommand("SP_GetUsuario", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                Usuario usuario;
                while (dr.Read())
                {
                    usuario = new Usuario();
                    usuario.IdUsuario = dr.GetInt32(0);
                    usuario.IdPerfil = dr.GetInt32(1);
                    usuario.Nombre = dr.GetString(2);
                    usuario.Paterno = dr.GetString(3);
                    usuario.Materno = dr.GetString(4);
                    usuario.Username = dr.GetString(5);
                    usuario.Contraseña = dr.GetString(6);
                    usuario.CorreoElectronico = dr.GetString(7);
                    usuario.IdArea = dr.GetInt32(8);

                    // --- ESTA ES LA LÓGICA CORREGIDA ---
                    // Leemos el valor de la columna 10 (MicrosoftIdentifier).
                    // Se usa !dr.IsDBNull para evitar un error si el valor en la base de datos es NULL.
                    if (!dr.IsDBNull(10))
                    {
                        usuario.MicrosoftIdentifier = dr.GetString(10);
                    }

                    lista.Add(usuario);
                }
            }
            catch (Exception ex)
            {
                // Esto te ayudará a ver errores en la ventana de Salida de Visual Studio
                System.Diagnostics.Debug.WriteLine("Error en GetUsuarios: " + ex.Message);
                lista = new List<Usuario>();
            }
            finally
            {
                // Es una buena práctica cerrar la conexión de esta forma
                if (conn.State == System.Data.ConnectionState.Open)
                {
                    conn.Close();
                }
            }
            return lista;
        }

        public List<Usuario> GetUsuarios3()
        {
            List<Usuario> lista = new List<Usuario>();
            try
            {
                string variable = (string)System.Web.HttpContext.Current.Session["Correo"];
                SqlCommand cmd = new SqlCommand("SP_GetUsuario3", conn);
                cmd.Parameters.AddWithValue("@correoelectronico", variable);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                Usuario usuario;
                while (dr.Read())
                {
                    usuario = new Usuario();
                    //usuario.Nombre = dr.GetString(0); 
                    usuario.CorreoElectronico = dr.GetString(0);

                    lista.Add(usuario);
                    usuario = null;
                }
            }
            catch (Exception ex)
            {
                lista = new List<Usuario>();
            }
            finally
            {
                conn.Close();
            }
            return lista;
        }

        /////////////// SEGUIMIENTO ACADEMICO /////////////////

        public int SetCPAEtapa(int idCPA, int etapa)
        {
            int res = 0;
            try
            {
                string sql = "SetCPAEtapa";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idcpa", idCPA);
                cmd.Parameters.AddWithValue("@etapa", etapa);
                conn.Open();
                res = (int)cmd.ExecuteScalar();
                conn.Close();
                return res;
            }
            catch (Exception ex)
            {
                res = 0;
            }
            finally
            {
                conn.Close();
            }
            return res;
        }

        public List<IndexValidacion> GetIndexValidacion()
        {
            List<IndexValidacion> lista = new List<IndexValidacion>();
            try
            {
                string sql = "GetAvancesCPA";
                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                IndexValidacion ivm;
                while (dr.Read())
                {
                    ivm = new IndexValidacion();
                    ivm.Id = dr.GetInt32(0);
                    ivm.Nombre = dr.GetString(1);
                    ivm.Matricula = dr.GetString(2);
                    ivm.Area = dr.GetString(3);
                    ivm.Grado = dr.GetString(4);
                    ivm.Grupo = dr.GetString(5);
                    ivm.Turno = dr.GetString(6);
                    ivm.Proyecto = dr.GetString(7);
                    lista.Add(ivm);
                    ivm = null;
                }
            }
            catch (Exception ex)
            {
                lista = new List<IndexValidacion>();
            }
            finally
            {
                conn.Close();
            }
            return lista;
        }

        public List<IndexValidacion> GetIndexValidacion(int Area)
        {
            List<IndexValidacion> lista = new List<IndexValidacion>();
            try
            {
                string sql = "GetAvancesCPA @idarea = " + Area;
                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                IndexValidacion ivm;
                while (dr.Read())
                {
                    ivm = new IndexValidacion();
                    ivm.Id = dr.GetInt32(0);
                    ivm.Nombre = dr.GetString(1);
                    ivm.Matricula = dr.GetString(2);
                    ivm.Area = dr.GetString(3);
                    ivm.Grado = dr.GetString(4);
                    ivm.Grupo = dr.GetString(5);
                    ivm.Turno = dr.GetString(6);
                    ivm.Proyecto = dr.GetString(7);
                    lista.Add(ivm);
                    ivm = null;
                }
            }
            catch (Exception ex)
            {
                lista = new List<IndexValidacion>();
            }
            finally
            {
                conn.Close();
            }
            return lista;
        }

        public List<IndexValidacion> GetHistIndexValidacion(int Area, int ida, int idp)
        {
            List<IndexValidacion> lista = new List<IndexValidacion>();
            try
            {
                string sql = "GetHistAvancesCPA";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idarea", Area);
                cmd.Parameters.AddWithValue("@ida", ida);
                cmd.Parameters.AddWithValue("@idp", idp);

                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                IndexValidacion ivm;
                while (dr.Read())
                {
                    ivm = new IndexValidacion();
                    ivm.Id = dr.GetInt32(0);
                    ivm.Nombre = dr.GetString(1);
                    ivm.Matricula = dr.GetString(2);
                    ivm.Area = dr.GetString(3);
                    ivm.Grado = dr.GetString(4);
                    ivm.Grupo = dr.GetString(5);
                    ivm.Turno = dr.GetString(6);
                    ivm.Proyecto = dr.GetString(7);
                    lista.Add(ivm);
                    ivm = null;
                }
            }
            catch (Exception ex)
            {
                lista = new List<IndexValidacion>();
            }
            finally
            {
                conn.Close();
            }
            return lista;
        }

        public int SetAsesor(Asesor usu, int opcion)
        {
            int res = 0;
            try
            {
                string sql = "SetAsesor";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idu", usu.IdAsesor);
                cmd.Parameters.AddWithValue("@nombre", usu.Nombre);
                cmd.Parameters.AddWithValue("@paterno", usu.Paterno);
                cmd.Parameters.AddWithValue("@materno", usu.Materno);
                cmd.Parameters.AddWithValue("@username", usu.Username);
                cmd.Parameters.AddWithValue("@contra", usu.Password1);
                cmd.Parameters.AddWithValue("correo", usu.CorreoElectronico);
                cmd.Parameters.AddWithValue("@microsoftIdentifier", usu.MicrosoftIdentifier ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@tel", usu.Telefono);
                cmd.Parameters.AddWithValue("@ida", usu.IdArea);
                cmd.Parameters.AddWithValue("@op", opcion);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
                res = 1;
            }
            catch (Exception ex)
            {
                res = 0;
            }
            finally
            {
                conn.Close();
            }
            return res;
        }


        public List<Asesor> GetAsesor()
        {
            List<Asesor> lista = new List<Asesor>();
            try
            {
                string sql = "GetAsesor";
                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                Asesor usu;
                while (dr.Read())
                {
                    usu = new Asesor();
                    usu.IdAsesor = dr.GetInt32(0);
                    usu.Nombre = dr.GetString(1);
                    usu.CorreoElectronico = dr.GetString(2);
                    usu.Telefono = dr.GetString(3);
                    usu.Username = dr.GetString(4);
                    usu.Password1 = dr.GetString(5);
                    usu.IdArea = dr.GetInt32(6);
                    usu.Paterno = dr.GetString(7);
                    usu.Materno = dr.GetString(8);
                    lista.Add(usu);
                    usu = null;
                }
            }
            catch (Exception ex)
            {
                lista = new List<Asesor>();
            }
            finally
            {
                conn.Close();
            }
            return lista;
        }


        public List<Asesor> GetAsesor(int Area)
        {
            List<Asesor> lista = new List<Asesor>();
            try
            {
                string sql = "GetAsesor @idarea = " + Area;
                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                Asesor usu;
                while (dr.Read())
                {
                    usu = new Asesor();
                    usu.IdAsesor = dr.GetInt32(0);
                    usu.Nombre = dr.GetString(1);
                    usu.CorreoElectronico = dr.GetString(2);
                    usu.Telefono = dr.GetString(3);
                    usu.Username = dr.GetString(4);
                    usu.Password1 = dr.GetString(5);
                    usu.IdArea = dr.GetInt32(6);
                    usu.Paterno = dr.GetString(7);
                    usu.Materno = dr.GetString(8);
                    lista.Add(usu);
                    usu = null;
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                lista = new List<Asesor>();
            }
            return lista;
        }

        public int SetSeguimiento1(Seguimiento seg, int opcion)
        {
            string variable = (string)System.Web.HttpContext.Current.Session["Mat"];
            int res = 0;
            try
            {
                string sql = "SetSeguimiento1";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", seg.IdSeguimiento);
                cmd.Parameters.AddWithValue("@ase", seg.IdAsesor);
                cmd.Parameters.AddWithValue("@corr", seg.CorreoElectronicoAsesor);
                cmd.Parameters.AddWithValue("@tela", seg.TelefonoAsesor);
                cmd.Parameters.AddWithValue("@asee", seg.AsesorEmpresarial);
                cmd.Parameters.AddWithValue("@corre", seg.CorreoElectronicoEmpresario);
                cmd.Parameters.AddWithValue("@tele", seg.TelefonoEmpresario);
                cmd.Parameters.AddWithValue("@pro", seg.Proyecto);
                cmd.Parameters.AddWithValue("@obj", seg.Objetivo);
                cmd.Parameters.AddWithValue("@des", seg.Descripcion);
                cmd.Parameters.AddWithValue("@fec", seg.FechaRegistro);
                cmd.Parameters.AddWithValue("@idusuario", seg.IdUsuario);
                cmd.Parameters.AddWithValue("@nombre", seg.Nombre);
                cmd.Parameters.AddWithValue("@op", opcion);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
                res = 1;
            }
            catch (Exception ex)
            {
                res = 0;
            }
            finally
            {
                conn.Close();
            }
            return res;
        }


        public List<Seguimiento> GetSeguimiento()
        {
            List<Seguimiento> lista = new List<Seguimiento>();
            try
            {
                string sql = "GetSeguimiento";
                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                Seguimiento seg;
                while (dr.Read())
                {
                    seg = new Seguimiento();
                    seg.IdSeguimiento = dr.GetInt32(0);
                    seg.IdAsesor = dr.GetInt32(1);
                    seg.CorreoElectronicoAsesor = dr.GetString(2);
                    seg.TelefonoAsesor = dr.GetString(3);
                    seg.AsesorEmpresarial = dr.GetString(4);
                    seg.CorreoElectronicoEmpresario = dr.GetString(5);
                    seg.TelefonoEmpresario = dr.GetString(6);
                    seg.Proyecto = dr.GetString(7);
                    seg.Objetivo = dr.GetString(8);
                    seg.Descripcion = dr.GetString(9);
                    seg.FechaRegistro = dr.GetDateTime(10);
                    seg.IdUsuario = dr.GetString(11);
                    seg.Nombre = dr.GetString(12);
                    lista.Add(seg);
                    seg = null;
                }
            }
            catch (Exception ex)
            {
                lista = new List<Seguimiento>();
            }
            finally
            {
                conn.Close();
            }
            return lista;
        }

        public List<Seguimiento> GetSeguimiento(int Area)
        {
            List<Seguimiento> lista = new List<Seguimiento>();
            try
            {
                string sql = "GetSeguimiento @idarea = " + Area;
                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                Seguimiento seg;
                while (dr.Read())
                {
                    seg = new Seguimiento();
                    seg.IdSeguimiento = dr.GetInt32(0);
                    seg.IdAsesor = dr.GetInt32(1);
                    seg.CorreoElectronicoAsesor = dr.GetString(2);
                    seg.TelefonoAsesor = dr.GetString(3);
                    seg.AsesorEmpresarial = dr.GetString(4);
                    seg.CorreoElectronicoEmpresario = dr.GetString(5);
                    seg.TelefonoEmpresario = dr.GetString(6);
                    seg.Proyecto = dr.GetString(7);
                    seg.Objetivo = dr.GetString(8);
                    seg.Descripcion = dr.GetString(9);
                    seg.FechaRegistro = dr.GetDateTime(10);
                    seg.IdUsuario = dr.GetString(11);
                    seg.Nombre = dr.GetString(12);
                    lista.Add(seg);
                    seg = null;
                }
            }
            catch (Exception ex)
            {
                lista = new List<Seguimiento>();
            }
            finally
            {
                conn.Close();
            }
            return lista;
        }

        public List<Seguimiento> GetHistSeguimiento(int Area, int? ida, int? idp)
        {
            List<Seguimiento> lista = new List<Seguimiento>();
            try
            {
                string sql = "GetHistSeguimiento";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@idarea", Area);
                cmd.Parameters.AddWithValue("@ida", ida);
                cmd.Parameters.AddWithValue("@idp", idp);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                Seguimiento seg;
                while (dr.Read())
                {
                    seg = new Seguimiento();
                    seg.IdSeguimiento = dr.GetInt32(0);
                    seg.IdAsesor = dr.GetInt32(1);
                    seg.CorreoElectronicoAsesor = dr.GetString(2);
                    seg.TelefonoAsesor = dr.GetString(3);
                    seg.AsesorEmpresarial = dr.GetString(4);
                    seg.CorreoElectronicoEmpresario = dr.GetString(5);
                    seg.TelefonoEmpresario = dr.GetString(6);
                    seg.Proyecto = dr.GetString(7);
                    seg.Objetivo = dr.GetString(8);
                    seg.Descripcion = dr.GetString(9);
                    seg.FechaRegistro = dr.GetDateTime(10);
                    seg.IdUsuario = dr.GetString(11);
                    seg.Nombre = dr.GetString(12);
                    lista.Add(seg);
                    seg = null;
                }
            }
            catch (Exception ex)
            {
                lista = new List<Seguimiento>();
            }
            finally
            {
                conn.Close();
            }
            return lista;
        }

        public List<Seguimiento> GetHistSeguimientoTodasLasAreas(int? ida, int? idp)
        {
            var lista = new List<Seguimiento>();

            try
            {
                // Usamos el catálogo de áreas ya existente
                var areas = GetAreas(); // este método ya lo usas en otros controladores

                foreach (var area in areas)
                {
                    var parciales = GetHistSeguimiento(area.IdArea, ida, idp);
                    if (parciales != null && parciales.Count > 0)
                    {
                        lista.AddRange(parciales);
                    }
                }
            }
            catch (Exception)
            {
                lista = new List<Seguimiento>();
            }

            return lista;
        }

        public List<Seguimiento> GetSeguimiento2(string idusuario)
        {
            List<Seguimiento> lista = new List<Seguimiento>();
            try
            {
                string sql = "GetSeguimiento2";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idusuario", idusuario);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                Seguimiento seg;
                while (dr.Read())
                {
                    seg = new Seguimiento();
                    seg.IdSeguimiento = dr.GetInt32(0);
                    seg.IdAsesor = dr.GetInt32(1);
                    seg.CorreoElectronicoAsesor = dr.GetString(2);
                    seg.TelefonoAsesor = dr.GetString(3);
                    seg.AsesorEmpresarial = dr.GetString(4);
                    seg.CorreoElectronicoEmpresario = dr.GetString(5);
                    seg.TelefonoEmpresario = dr.GetString(6);
                    seg.Proyecto = dr.GetString(7);
                    seg.Objetivo = dr.GetString(8);
                    seg.Descripcion = dr.GetString(9);
                    seg.FechaRegistro = dr.GetDateTime(10);
                    seg.IdUsuario = dr.GetString(11);
                    seg.Nombre = dr.GetString(12);
                    lista.Add(seg);
                    seg = null;
                }
            }
            catch (Exception ex)
            {
                lista = new List<Seguimiento>();
            }
            finally
            {
                conn.Close();
            }
            return lista;
        }

        public List<Carrera> GetCarrera()
        {
            List<Carrera> lista = new List<Carrera>();
            try
            {
                string sql = "GetCarrera";
                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                Carrera seg;
                while (dr.Read())
                {
                    seg = new Carrera();
                    seg.IdArea = dr.GetInt32(0);
                    seg.Area = dr.GetString(1);
                    lista.Add(seg);
                    seg = null;
                }
            }
            catch (Exception ex)
            {
                lista = new List<Carrera>();
            }
            finally
            {
                conn.Close();
            }
            return lista;
        }

        public List<IndexAsesorAlumno> GetCPAAsesor()
        {
            List<IndexAsesorAlumno> lista = new List<IndexAsesorAlumno>();
            try
            {
                SqlCommand cmd = new SqlCommand("SP_GetCPAAsesor", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                IndexAsesorAlumno cpa;
                while (dr.Read())
                {
                    cpa = new IndexAsesorAlumno();
                    cpa.IdIndex = dr.GetInt32(0);
                    cpa.Nombre = dr.GetString(1);
                    cpa.Grado = dr.GetString(2);
                    cpa.Grupo = dr.GetString(3);
                    cpa.Turno = dr.GetString(4);
                    cpa.IdUsuario = dr.GetString(5);
                    cpa.NombreAsesor = dr.GetString(6);
                    cpa.Paterno = dr.GetString(7);
                    cpa.Materno = dr.GetString(8);
                    lista.Add(cpa);
                    cpa = null;
                }
            }
            catch (Exception ex)
            {
                lista = new List<IndexAsesorAlumno>();
            }
            finally
            {
                conn.Close();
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
                SqlCommand cmd = new SqlCommand("SP_GetCPAAsesorIMG", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idarea", Area);
                cmd.Parameters.AddWithValue("@idu", idu);
                cmd.Parameters.AddWithValue("@idusuario", idusuario);
                cmd.Parameters.AddWithValue("@tipo", tipo);
                conn.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                IndexAsesorAlumno cpa;
                while (dr.Read())
                {
                    Debug.WriteLine(dr["Foto"]);

                    cpa = new IndexAsesorAlumno();
                    cpa.IdIndex = 0; // No viene del SP
                    cpa.Nombre = dr["Nombre"].ToString();
                    cpa.Grado = dr["Grado"].ToString();
                    cpa.Grupo = dr["Grupo"].ToString();
                    cpa.Turno = dr["Turno"].ToString();
                    cpa.IdUsuario = dr["Matricula"].ToString();
                    cpa.NombreAsesor = dr["Nombre"].ToString();
                    cpa.Paterno = dr["Paterno"].ToString();
                    cpa.Materno = dr["Materno"].ToString();
                    cpa.Foto = dr["Foto"] == DBNull.Value ? null : dr["Foto"].ToString();
                    lista.Add(cpa);
                }
            }
            catch (Exception)
            {
                lista = new List<IndexAsesorAlumno>();
            }
            finally
            {
                conn.Close();
            }

            return lista;
        }


        public List<IndexAsesorAlumno> GetCPAAsesor(int Area, string idu, string idusuario, int tipo)
        {
            List<IndexAsesorAlumno> lista = new List<IndexAsesorAlumno>();
            try
            {
                string sql = "SP_GetCPAAsesor";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idarea", Area);
                cmd.Parameters.AddWithValue("@idu", idu);
                cmd.Parameters.AddWithValue("@idusuario", idusuario);
                cmd.Parameters.AddWithValue("@tipo", tipo);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                IndexAsesorAlumno cpa;
                while (dr.Read())
                {
                    cpa = new IndexAsesorAlumno();
                    cpa.IdIndex = dr.GetInt32(0);
                    cpa.Nombre = dr.GetString(1);
                    cpa.Grado = dr.GetString(2);
                    cpa.Grupo = dr.GetString(3);
                    cpa.Turno = dr.GetString(4);
                    cpa.IdUsuario = dr.GetString(5);
                    cpa.NombreAsesor = dr.GetString(6);
                    cpa.Paterno = dr.GetString(7);
                    cpa.Materno = dr.GetString(8);
                    lista.Add(cpa);
                    cpa = null;
                }
            }
            catch (Exception ex)
            {
                lista = new List<IndexAsesorAlumno>();
            }
            finally
            {
                conn.Close();
            }
            return lista;
        }

        public List<IndexAsesorAlumno> GetHistCPAAsesor(int Area, string idu, string idusuario, int tipo, int ida, int idp)
        {
            List<IndexAsesorAlumno> lista = new List<IndexAsesorAlumno>();
            try
            {
                string sql = "SP_GetHistCPAAsesor";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idarea", Area);
                cmd.Parameters.AddWithValue("@idu", idu);
                cmd.Parameters.AddWithValue("@idusuario", idusuario);
                cmd.Parameters.AddWithValue("@tipo", tipo);
                cmd.Parameters.AddWithValue("@ida", ida);
                cmd.Parameters.AddWithValue("@idp", idp);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                IndexAsesorAlumno cpa;
                while (dr.Read())
                {
                    cpa = new IndexAsesorAlumno();
                    cpa.IdIndex = dr.GetInt32(0);
                    cpa.Nombre = dr.GetString(1);
                    cpa.Grado = dr.GetString(2);
                    cpa.Grupo = dr.GetString(3);
                    cpa.Turno = dr.GetString(4);
                    cpa.IdUsuario = dr.GetString(5);
                    cpa.NombreAsesor = dr.GetString(6);
                    cpa.Paterno = dr.GetString(7);
                    cpa.Materno = dr.GetString(8);
                    lista.Add(cpa);
                    cpa = null;
                }
            }
            catch (Exception ex)
            {
                lista = new List<IndexAsesorAlumno>();
            }
            finally
            {
                conn.Close();
            }
            return lista;
        }




        public List<IndexAlumno> GetAvanceAlumno(int Username)
        {
            List<IndexAlumno> lista = new List<IndexAlumno>();
            try
            {
                string sql = "SP_GetAvanceAlumno @username = " + Username;
                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                IndexAlumno cpa;
                while (dr.Read())
                {
                    cpa = new IndexAlumno();
                    cpa.IdIndex = dr.GetInt32(0);
                    cpa.Nombre = dr.GetString(1);
                    cpa.Grado = dr.GetString(2);
                    cpa.Grupo = dr.GetString(3);
                    cpa.Turno = dr.GetString(4);
                    cpa.IdUsuario = dr.GetString(5);
                    cpa.NombreAsesor = dr.GetString(6);
                    cpa.Paterno = dr.GetString(7);
                    cpa.Materno = dr.GetString(8);
                    lista.Add(cpa);
                    cpa = null;
                }
            }
            catch (Exception ex)
            {
                lista = new List<IndexAlumno>();
            }
            finally
            {
                conn.Close();
            }
            return lista;
        }


        public int SetAsesorAlumnoEtapa(int idindex, int etapa)
        {
            int res = 0;
            string sql = "SetAsesorAlumnoEtapa";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@id", idindex);
            cmd.Parameters.AddWithValue("@etapa", etapa);
            conn.Open();
            res = (int)cmd.ExecuteScalar();
            conn.Close();
            return res;

        }

        public Etapas GetEtapa(int idindex)
        {
            Etapas avance = new Etapas();
            try
            {
                string sql = "SELECT TOP(1) IdAvance, Etapa1, Etapa1Fecha, Etapa2, Etapa2Fecha, Etapa3, Etapa3Fecha, Etapa4, " +
               "Etapa4Fecha, Etapa5, Etapa5Fecha, Etapa6, Etapa6Fecha, Progreso, IdIndex FROM Etapas WHERE (IdIndex = '" + idindex + "')"; // Consulta
                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    avance.IdAvance = dr.GetInt32(0); // Convert.ToInt32(dr["IdUsuario"])
                    avance.Etapa1 = dr.GetBoolean(1);
                    avance.Etapa1Fecha = dr.GetDateTime(2);
                    avance.Etapa2 = dr.GetBoolean(3);
                    avance.Etapa2Fecha = dr.GetDateTime(4);
                    avance.Etapa3 = dr.GetBoolean(5);
                    avance.Etapa3Fecha = dr.GetDateTime(6);
                    avance.Etapa4 = dr.GetBoolean(7);
                    avance.Etapa4Fecha = dr.GetDateTime(8);
                    avance.Etapa5 = dr.GetBoolean(9);
                    avance.Etapa5Fecha = dr.GetDateTime(10);
                    avance.Etapa6 = dr.GetBoolean(11);
                    avance.Etapa6Fecha = dr.GetDateTime(12);
                    avance.Progreso = dr.GetInt32(13);
                    avance.IdIndex = dr.GetInt32(14);
                }
            }
            // Cierra la conexion al servidor de base de datos
            catch (Exception ex)
            {
                avance = new Etapas();
            }
            finally
            {
                conn.Close();
            }
            return avance;
        }

        public List<DetallesAsesor> GetDetallesAsesor()
        {
            List<DetallesAsesor> lista = new List<DetallesAsesor>();
            try
            {
                SqlCommand cmd = new SqlCommand("SP_DetallesAsesor", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                DetallesAsesor cpa;
                while (dr.Read())
                {
                    cpa = new DetallesAsesor();
                    cpa.Id = dr.GetInt32(0);
                    cpa.Nombre = dr.GetString(1);
                    cpa.Area = dr.GetString(2);
                    cpa.Grado = dr.GetString(3);
                    cpa.Grupo = dr.GetString(4);
                    cpa.Turno = dr.GetString(5);
                    cpa.IdUsuario = dr.GetString(6);
                    cpa.NombreAsesor = dr.GetString(7);
                    cpa.Objetivo = dr.GetString(8);
                    cpa.Descripcion = dr.GetString(9);
                    cpa.Proyecto = dr.GetString(10);

                    lista.Add(cpa);
                    cpa = null;
                }
            }
            catch (Exception ex)
            {
                lista = new List<DetallesAsesor>();
            }
            finally
            {
                conn.Close();
            }
            return lista;
        }
        public List<IndexSeguimiento> GetIndexSeguimientoConFoto(int idarea)
        {
            List<IndexSeguimiento> lista = new List<IndexSeguimiento>();

            {
                SqlCommand cmd = new SqlCommand("SP_GetIndexSeguimientoConFoto", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idarea", idarea);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    IndexSeguimiento seg = new IndexSeguimiento
                    {
                        Id = Convert.ToInt32(dr["IdSeguimiento"]),
                        Nombre = dr["Nombre"].ToString(),
                        IdUsuario = dr["Matricula"].ToString(),
                        AsesorEmpresarial = dr["AsesorEmresarial"].ToString(),
                        AsesorAcademico = dr["NombreAsesor"].ToString(),
                        Paterno = dr["Paterno"].ToString(),
                        Materno = dr["Materno"].ToString(),
                        FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"]),
                        Grado = dr["Grado"].ToString(),
                        Grupo = dr["Grupo"].ToString(),
                        Foto = dr["Foto"] != DBNull.Value ? dr["Foto"].ToString() : null
                    };
                    lista.Add(seg);
                }
            }

            return lista;
        }


        public List<IndexSeguimiento> GetIndexSeguimiento()
        {
            List<IndexSeguimiento> lista = new List<IndexSeguimiento>();
            try
            {
                SqlCommand cmd = new SqlCommand("SP_GetIndexSeguimiento", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                IndexSeguimiento cpa;
                while (dr.Read())
                {
                    cpa = new IndexSeguimiento();
                    cpa.Id = dr.GetInt32(0);
                    cpa.Nombre = dr.GetString(1);
                    cpa.IdUsuario = dr.GetString(2);

                    cpa.AsesorEmpresarial = dr.GetString(3);
                    cpa.AsesorAcademico = dr.GetString(4);
                    cpa.Paterno = dr.GetString(5);
                    cpa.Materno = dr.GetString(6);

                    cpa.FechaRegistro = dr.GetDateTime(7);
                    cpa.Grado = dr.GetString(8);  // nuevo
                    cpa.Grupo = dr.GetString(9);  // nuevo


                    lista.Add(cpa);
                    cpa = null;
                }
            }
            catch (Exception ex)
            {
                lista = new List<IndexSeguimiento>();
            }
            finally
            {
                conn.Close();
            }
            return lista;
        }

        public List<IndexSeguimiento> GetIndexSeguimiento(int Area)
        {
            List<IndexSeguimiento> lista = new List<IndexSeguimiento>();
            try
            {
                string sql = "SP_GetIndexSeguimiento @idarea = " + Area;
                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                IndexSeguimiento cpa;
                while (dr.Read())
                {
                    cpa = new IndexSeguimiento();
                    cpa.Id = dr.GetInt32(0);
                    cpa.Nombre = dr.GetString(1);
                    cpa.IdUsuario = dr.GetString(2);
                    cpa.AsesorEmpresarial = dr.GetString(3);
                    cpa.AsesorAcademico = dr.GetString(4);
                    cpa.Paterno = dr.GetString(5);
                    cpa.Materno = dr.GetString(6);
                    cpa.FechaRegistro = dr.GetDateTime(7);
                    cpa.Grado = dr.GetString(8);  // índice 8 = Grado
                    cpa.Grupo = dr.GetString(9);  // índice 9 = Grupo

                    lista.Add(cpa);
                    cpa = null;
                }
            }
            catch (Exception ex)
            {
                lista = new List<IndexSeguimiento>();
            }
            finally
            {
                conn.Close();
            }
            return lista;
        }

        public List<IndexSeguimiento> GetHistIndexSeguimiento(int Area, int? ida, int? idp)
        {
            List<IndexSeguimiento> lista = new List<IndexSeguimiento>();
            try
            {
                string sql = "SP_GetHistIndexSeguimiento ";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@idarea", Area);
                cmd.Parameters.AddWithValue("@ida", ida);
                cmd.Parameters.AddWithValue("@idp", idp);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                IndexSeguimiento cpa;
                while (dr.Read())
                {
                    cpa = new IndexSeguimiento();
                    cpa.Id = dr.GetInt32(0);
                    cpa.Nombre = dr.GetString(1);
                    cpa.IdUsuario = dr.GetString(2);
                    cpa.AsesorEmpresarial = dr.GetString(3);
                    cpa.AsesorAcademico = dr.GetString(4);
                    cpa.Paterno = dr.GetString(5);
                    cpa.Materno = dr.GetString(6);
                    cpa.FechaRegistro = dr.GetDateTime(7);
                    cpa.Grado = dr.GetString(8);  // índice 8 = Grado
                    cpa.Grupo = dr.GetString(9);  // índice 9 = Grupo

                    lista.Add(cpa);
                    cpa = null;
                }
            }
            catch (Exception ex)
            {
                lista = new List<IndexSeguimiento>();
            }
            finally
            {
                conn.Close();
            }
            return lista;
        }

        public int GetIdCPA_Mat(string matricula)  // Obtener el IdCPA con la matricula
        {
            int idCPA = 0;
            try
            {
                SqlCommand cmd = new SqlCommand("Sp_GetEtapasIDs", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@op", 1);
                cmd.Parameters.AddWithValue("@matricula", matricula);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    idCPA = dr.GetInt32(0);
                }

                conn.Close();
                return idCPA;
            }
            catch (Exception e)
            {
                conn.Close();
                return 0;
            }
        }

        public int GetHistIdCPA_Mat(string matricula, int ida, int idp)  // Obtener el IdCPA con la matricula
        {
            int idCPA = 0;
            try
            {
                SqlCommand cmd = new SqlCommand("Sp_GetHistEtapasIDs", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@op", 1);
                cmd.Parameters.AddWithValue("@matricula", matricula);
                cmd.Parameters.AddWithValue("@ida", ida);
                cmd.Parameters.AddWithValue("@idp", idp);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    idCPA = dr.GetInt32(0);
                }

                conn.Close();
                return idCPA;
            }
            catch (Exception e)
            {
                conn.Close();
                return 0;
            }
        }

        public List<SeguimientoAdministrativo> GetSeguimientoAdministrativos(int idarea)
        {
            List<SeguimientoAdministrativo> lista = new List<SeguimientoAdministrativo>();
            try
            {
                SqlCommand cmd = new SqlCommand("SP_GETSeguimientoAdministrativo", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idarea", idarea);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                SeguimientoAdministrativo segadmin;
                while (dr.Read())
                {
                    segadmin = new SeguimientoAdministrativo();
                    segadmin.Grado = !dr.IsDBNull(0) ? dr.GetString(0) : "";
                    segadmin.Grupo = !dr.IsDBNull(1) ? dr.GetString(1) : "";
                    segadmin.Turno = !dr.IsDBNull(2) ? dr.GetString(2) : "";
                    segadmin.Nombre = !dr.IsDBNull(3) ? dr.GetString(3) : "";
                    segadmin.Username = !dr.IsDBNull(4) ? dr.GetString(4) : "";
                    segadmin.Paterno = !dr.IsDBNull(5) ? dr.GetString(5) : "";
                    segadmin.Materno = !dr.IsDBNull(6) ? dr.GetString(6) : "";
                    segadmin.NombreAlumno = !dr.IsDBNull(7) ? dr.GetString(7) : "";
                    segadmin.Id_SegimientoAdmin = !dr.IsDBNull(8) ? dr.GetInt32(8) : 0;
                    segadmin.Matricula = !dr.IsDBNull(9) ? dr.GetString(9) : "";
                    segadmin.cv = !dr.IsDBNull(10) ? dr.GetBoolean(10) : false;
                    segadmin.cv_fecha = !dr.IsDBNull(11) ? dr.GetDateTime(11) : DateTime.MinValue;
                    segadmin.cv_estado = !dr.IsDBNull(12) ? dr.GetString(12) : "";
                    segadmin.cv_nombreArchivo = !dr.IsDBNull(13) ? dr.GetString(13) : "";
                    segadmin.sf = !dr.IsDBNull(14) ? dr.GetBoolean(14) : false;
                    segadmin.sf_fecha = !dr.IsDBNull(15) ? dr.GetDateTime(15) : DateTime.MinValue;
                    segadmin.sf_estado = !dr.IsDBNull(16) ? dr.GetString(16) : "";
                    segadmin.sf_nombreArchivo = !dr.IsDBNull(17) ? dr.GetString(17) : "";
                    segadmin.cpa = !dr.IsDBNull(18) ? dr.GetBoolean(18) : false;
                    segadmin.cpa_fecha = !dr.IsDBNull(19) ? dr.GetDateTime(19) : DateTime.MinValue;
                    segadmin.cpa_estado = !dr.IsDBNull(20) ? dr.GetString(20) : "";
                    segadmin.cpa_nombreArchivo = !dr.IsDBNull(21) ? dr.GetString(21) : "";
                    segadmin.caa = !dr.IsDBNull(22) ? dr.GetBoolean(22) : false;
                    segadmin.caa_fecha = !dr.IsDBNull(23) ? dr.GetDateTime(23) : DateTime.MinValue;
                    segadmin.caa_estado = !dr.IsDBNull(24) ? dr.GetString(24) : "";
                    segadmin.caa_nombreArchivo = !dr.IsDBNull(25) ? dr.GetString(25) : "";
                    segadmin.re = !dr.IsDBNull(26) ? dr.GetBoolean(26) : false;
                    segadmin.re_fecha = !dr.IsDBNull(27) ? dr.GetDateTime(27) : DateTime.MinValue;
                    segadmin.re_estado = !dr.IsDBNull(28) ? dr.GetString(28) : "";
                    segadmin.re_nombreArchivo = !dr.IsDBNull(29) ? dr.GetString(29) : "";
                    segadmin.dic = !dr.IsDBNull(30) ? dr.GetBoolean(30) : false;
                    segadmin.dic_fecha = !dr.IsDBNull(31) ? dr.GetDateTime(31) : DateTime.MinValue;
                    segadmin.dic_estado = !dr.IsDBNull(32) ? dr.GetString(32) : "";
                    segadmin.dic_nombreArchivo = !dr.IsDBNull(33) ? dr.GetString(33) : "";
                    segadmin.prot = !dr.IsDBNull(34) ? dr.GetBoolean(34) : false;
                    segadmin.prot_fecha = !dr.IsDBNull(35) ? dr.GetDateTime(35) : DateTime.MinValue;
                    segadmin.prot_estado = !dr.IsDBNull(36) ? dr.GetString(36) : "";
                    segadmin.prot_nombreArchivo = !dr.IsDBNull(37) ? dr.GetString(37) : "";
                    segadmin.rp = !dr.IsDBNull(38) ? dr.GetBoolean(38) : false;
                    segadmin.rp_fecha = !dr.IsDBNull(39) ? dr.GetDateTime(39) : DateTime.MinValue;
                    segadmin.rp_estado = !dr.IsDBNull(40) ? dr.GetString(40) : "";
                    segadmin.rp_nombreArchivo = !dr.IsDBNull(41) ? dr.GetString(41) : "";
                    segadmin.cta = !dr.IsDBNull(42) ? dr.GetBoolean(42) : false;
                    segadmin.cta_fecha = !dr.IsDBNull(43) ? dr.GetDateTime(43) : DateTime.MinValue;
                    segadmin.cta_estado = !dr.IsDBNull(44) ? dr.GetString(44) : "";
                    segadmin.cta_nombreArchivo = !dr.IsDBNull(45) ? dr.GetString(45) : "";
                    segadmin.cvIG = !dr.IsDBNull(46) ? dr.GetBoolean(46) : false;
                    segadmin.cvIG_ESTADO = !dr.IsDBNull(47) ? dr.GetString(47) : "";
                    segadmin.cvIG_nombreArchivo = !dr.IsDBNull(48) ? dr.GetString(48) : "";
                    segadmin.cvIG_fecha = !dr.IsDBNull(49) ? dr.GetDateTime(49) : DateTime.MinValue;
                    segadmin.Año = !dr.IsDBNull(50) ? dr.GetString(50) : "";
                    segadmin.Periodo = !dr.IsDBNull(51) ? dr.GetString(51) : "";
                    segadmin.IdArea = !dr.IsDBNull(52) ? dr.GetInt32(52) : 0;
                    segadmin.Area = !dr.IsDBNull(53) ? dr.GetString(53) : "";

                    lista.Add(segadmin);
                    segadmin = null;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }
            return lista;
        }

        public List<SeguimientoAdministrativo> GetHistSeguimientoAdministrativos(int idarea, int ida, int idp)
        {
            List<SeguimientoAdministrativo> lista = new List<SeguimientoAdministrativo>();
            try
            {
                SqlCommand cmd = new SqlCommand("SP_GETHistSeguimientoAdministrativo", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idarea", idarea);
                cmd.Parameters.AddWithValue("@ida", ida);
                cmd.Parameters.AddWithValue("@idp", idp);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                SeguimientoAdministrativo segadmin;
                while (dr.Read())
                {
                    segadmin = new SeguimientoAdministrativo();
                    segadmin.Grado = !dr.IsDBNull(0) ? dr.GetString(0) : "";
                    segadmin.Grupo = !dr.IsDBNull(1) ? dr.GetString(1) : "";
                    segadmin.Turno = !dr.IsDBNull(2) ? dr.GetString(2) : "";
                    segadmin.Nombre = !dr.IsDBNull(3) ? dr.GetString(3) : "";
                    segadmin.Username = !dr.IsDBNull(4) ? dr.GetString(4) : "";
                    segadmin.Paterno = !dr.IsDBNull(5) ? dr.GetString(5) : "";
                    segadmin.Materno = !dr.IsDBNull(6) ? dr.GetString(6) : "";
                    segadmin.NombreAlumno = !dr.IsDBNull(7) ? dr.GetString(7) : "";
                    segadmin.Id_SegimientoAdmin = !dr.IsDBNull(8) ? dr.GetInt32(8) : 0;
                    segadmin.Matricula = !dr.IsDBNull(9) ? dr.GetString(9) : "";
                    segadmin.cv = !dr.IsDBNull(10) ? dr.GetBoolean(10) : false;
                    segadmin.cv_fecha = !dr.IsDBNull(11) ? dr.GetDateTime(11) : DateTime.MinValue;
                    segadmin.cv_estado = !dr.IsDBNull(12) ? dr.GetString(12) : "";
                    segadmin.cv_nombreArchivo = !dr.IsDBNull(13) ? dr.GetString(13) : "";
                    segadmin.sf = !dr.IsDBNull(14) ? dr.GetBoolean(14) : false;
                    segadmin.sf_fecha = !dr.IsDBNull(15) ? dr.GetDateTime(15) : DateTime.MinValue;
                    segadmin.sf_estado = !dr.IsDBNull(16) ? dr.GetString(16) : "";
                    segadmin.sf_nombreArchivo = !dr.IsDBNull(17) ? dr.GetString(17) : "";
                    segadmin.cpa = !dr.IsDBNull(18) ? dr.GetBoolean(18) : false;
                    segadmin.cpa_fecha = !dr.IsDBNull(19) ? dr.GetDateTime(19) : DateTime.MinValue;
                    segadmin.cpa_estado = !dr.IsDBNull(20) ? dr.GetString(20) : "";
                    segadmin.cpa_nombreArchivo = !dr.IsDBNull(21) ? dr.GetString(21) : "";
                    segadmin.caa = !dr.IsDBNull(22) ? dr.GetBoolean(22) : false;
                    segadmin.caa_fecha = !dr.IsDBNull(23) ? dr.GetDateTime(23) : DateTime.MinValue;
                    segadmin.caa_estado = !dr.IsDBNull(24) ? dr.GetString(24) : "";
                    segadmin.caa_nombreArchivo = !dr.IsDBNull(25) ? dr.GetString(25) : "";
                    segadmin.re = !dr.IsDBNull(26) ? dr.GetBoolean(26) : false;
                    segadmin.re_fecha = !dr.IsDBNull(27) ? dr.GetDateTime(27) : DateTime.MinValue;
                    segadmin.re_estado = !dr.IsDBNull(28) ? dr.GetString(28) : "";
                    segadmin.re_nombreArchivo = !dr.IsDBNull(29) ? dr.GetString(29) : "";
                    segadmin.dic = !dr.IsDBNull(30) ? dr.GetBoolean(30) : false;
                    segadmin.dic_fecha = !dr.IsDBNull(31) ? dr.GetDateTime(31) : DateTime.MinValue;
                    segadmin.dic_estado = !dr.IsDBNull(32) ? dr.GetString(32) : "";
                    segadmin.dic_nombreArchivo = !dr.IsDBNull(33) ? dr.GetString(33) : "";
                    segadmin.prot = !dr.IsDBNull(34) ? dr.GetBoolean(34) : false;
                    segadmin.prot_fecha = !dr.IsDBNull(35) ? dr.GetDateTime(35) : DateTime.MinValue;
                    segadmin.prot_estado = !dr.IsDBNull(36) ? dr.GetString(36) : "";
                    segadmin.prot_nombreArchivo = !dr.IsDBNull(37) ? dr.GetString(37) : "";
                    segadmin.rp = !dr.IsDBNull(38) ? dr.GetBoolean(38) : false;
                    segadmin.rp_fecha = !dr.IsDBNull(39) ? dr.GetDateTime(39) : DateTime.MinValue;
                    segadmin.rp_estado = !dr.IsDBNull(40) ? dr.GetString(40) : "";
                    segadmin.rp_nombreArchivo = !dr.IsDBNull(41) ? dr.GetString(41) : "";
                    segadmin.cta = !dr.IsDBNull(42) ? dr.GetBoolean(42) : false;
                    segadmin.cta_fecha = !dr.IsDBNull(43) ? dr.GetDateTime(43) : DateTime.MinValue;
                    segadmin.cta_estado = !dr.IsDBNull(44) ? dr.GetString(44) : "";
                    segadmin.cta_nombreArchivo = !dr.IsDBNull(45) ? dr.GetString(45) : "";
                    segadmin.cvIG = !dr.IsDBNull(46) ? dr.GetBoolean(46) : false;
                    segadmin.cvIG_ESTADO = !dr.IsDBNull(47) ? dr.GetString(47) : "";
                    segadmin.cvIG_nombreArchivo = !dr.IsDBNull(48) ? dr.GetString(48) : "";
                    segadmin.cvIG_fecha = !dr.IsDBNull(49) ? dr.GetDateTime(49) : DateTime.MinValue;
                    segadmin.Año = !dr.IsDBNull(50) ? dr.GetString(50) : "";
                    segadmin.Periodo = !dr.IsDBNull(51) ? dr.GetString(51) : "";
                    segadmin.IdArea = !dr.IsDBNull(52) ? dr.GetInt32(52) : 0;
                    segadmin.Area = !dr.IsDBNull(53) ? dr.GetString(53) : "";

                    lista.Add(segadmin);
                    segadmin = null;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }
            return lista;
        }

        public List<VincSegAdmin> GetVincSegAdmins(int op = 1, int? idCarrera = null, int? idArea = null, int? idTurno = null, int? idGrado = null, int? idGrupo = null)
        {
            List<VincSegAdmin> lista = new List<VincSegAdmin>();
            try
            {
                SqlCommand cmd = new SqlCommand("SP_GetVincSegAdmin", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@op", op);
                cmd.Parameters.AddWithValue("@IdCarrera", idCarrera ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@IdArea", idArea ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@IdGrado", idGrado ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@IdGrupo", idGrupo ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@IdTurno", idTurno ?? (object)DBNull.Value);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    VincSegAdmin vincSegAdmin = new VincSegAdmin
                    {
                        Grado = dr.GetString(0),
                        Grupo = dr.GetString(1),
                        Turno = dr.GetString(2),
                        Area = dr.GetString(3),
                        Username = dr.GetString(4),
                        Paterno = dr.GetString(5),
                        Materno = dr.GetString(6),
                        Nombre = dr.GetString(7),
                        Id_SegimientoAdmin = !dr.IsDBNull(8) ? dr.GetInt32(8) : 0,
                        Matricula = !dr.IsDBNull(9) ? dr.GetString(9) : "",
                        cv = !dr.IsDBNull(10) ? dr.GetBoolean(10) : false,
                        cv_fecha = !dr.IsDBNull(11) ? dr.GetDateTime(11) : DateTime.MinValue,
                        cvIG = !dr.IsDBNull(12) ? dr.GetBoolean(12) : false,
                        cvIG_fecha = !dr.IsDBNull(13) ? dr.GetDateTime(13) : DateTime.MinValue,
                        sf = !dr.IsDBNull(14) ? dr.GetBoolean(14) : false,
                        sf_fecha = !dr.IsDBNull(15) ? dr.GetDateTime(15) : DateTime.MinValue,
                        cpa = !dr.IsDBNull(16) ? dr.GetBoolean(16) : false,
                        cpa_fecha = !dr.IsDBNull(17) ? dr.GetDateTime(17) : DateTime.MinValue,
                        caa = !dr.IsDBNull(18) ? dr.GetBoolean(18) : false,
                        caa_fecha = !dr.IsDBNull(19) ? dr.GetDateTime(19) : DateTime.MinValue,
                        re = !dr.IsDBNull(20) ? dr.GetBoolean(20) : false,
                        re_fecha = !dr.IsDBNull(21) ? dr.GetDateTime(21) : DateTime.MinValue,
                        dic = !dr.IsDBNull(22) ? dr.GetBoolean(22) : false,
                        dic_fecha = !dr.IsDBNull(23) ? dr.GetDateTime(23) : DateTime.MinValue,
                        prot = !dr.IsDBNull(24) ? dr.GetBoolean(24) : false,
                        prot_fecha = !dr.IsDBNull(25) ? dr.GetDateTime(25) : DateTime.MinValue,
                        rp = !dr.IsDBNull(26) ? dr.GetBoolean(26) : false,
                        rp_fecha = !dr.IsDBNull(27) ? dr.GetDateTime(27) : DateTime.MinValue,
                        cta = !dr.IsDBNull(28) ? dr.GetBoolean(28) : false,
                        cta_fecha = !dr.IsDBNull(29) ? dr.GetDateTime(29) : DateTime.MinValue,
                        Año = dr.GetString(30),
                        Periodo = dr.GetString(31),
                        IdCarrera = dr.GetInt32(32),
                        Carrera = dr.GetString(33),
                        IdArea = dr.GetInt32(34),
                        IdTurno = dr.GetInt32(35),
                        IdGrado = dr.GetInt32(36),
                        IdGrupo = dr.GetInt32(37)
                    };
                    lista.Add(vincSegAdmin);
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }
            return lista;
        }

        public List<Vinculacion> GetVinculacion(int op = 1, int? idCarrera = null, int? idArea = null, int? idTurno = null, int? idGrado = null, int? idGrupo = null)
        {
            List<Vinculacion> lista = new List<Vinculacion>();
            try
            {
                SqlCommand cmd = new SqlCommand("Sp_GetVinculacion", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@op", op);
                cmd.Parameters.AddWithValue("@IdCarrera", idCarrera);
                cmd.Parameters.AddWithValue("@IdArea", idArea);
                cmd.Parameters.AddWithValue("@IdGrado", idGrado);
                cmd.Parameters.AddWithValue("@IdGrupo", idGrupo);
                cmd.Parameters.AddWithValue("@IdTurno", idTurno);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                Vinculacion vinc;
                while (dr.Read())
                {
                    vinc = new Vinculacion();
                    vinc.Username = dr.GetString(0);
                    vinc.Nombre = dr.GetString(1);
                    vinc.Paterno = dr.GetString(2);
                    vinc.Materno = dr.GetString(3);
                    vinc.Carrera = dr.GetString(4);
                    vinc.Grado = dr.GetString(5);
                    vinc.Grupo = dr.GetString(6);
                    vinc.Turno = dr.GetString(7);
                    vinc.Periodo = dr.GetString(8);
                    vinc.Año = dr.GetString(9);
                    vinc.NSS = dr.GetString(10);
                    vinc.CURP = dr.GetString(11);
                    vinc.Celular = dr.GetString(12);
                    vinc.Telefono = dr.GetString(13);
                    vinc.CorreoElectronico = dr.GetString(14);
                    vinc.NombreEmpresa = dr.GetString(15);
                    vinc.NombreEmpresario = dr.GetString(16);
                    vinc.PuestoEmpresario = dr.GetString(17);
                    vinc.IdCarrera = dr.GetInt32(18);
                    vinc.IdArea = dr.GetInt32(19);
                    vinc.IdTurno = dr.GetInt32(20);
                    vinc.IdGrado = dr.GetInt32(21);
                    vinc.IdGrupo = dr.GetInt32(22);
                    vinc.IdAño = dr.GetInt32(23);
                    vinc.IdPeriodo = dr.GetInt32(24);
                    vinc.IdUsuario = dr.GetInt32(25);

                    lista.Add(vinc);
                    vinc = null;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }
            return lista;
        }

        // Métodos para Parques Industriales
        public string TestParquesTable()
        {
            try
            {
                string sql = "SELECT COUNT(*) FROM ParquesIndustriales";
                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();
                int count = (int)cmd.ExecuteScalar();
                return $"Tabla ParquesIndustriales existe con {count} registros";
            }
            catch (Exception ex)
            {
                return $"Error al acceder a la tabla: {ex.Message}";
            }
            finally
            {
                conn.Close();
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

                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    ParqueIndustrial parque = new ParqueIndustrial();
                    parque.IdParque = dr.GetInt32(0);
                    parque.NombreParque = dr.GetString(1);
                    parque.Direccion = dr.IsDBNull(2) ? null : dr.GetString(2);
                    parque.Colonia = dr.IsDBNull(3) ? null : dr.GetString(3);
                    parque.Ciudad = dr.GetString(4);
                    parque.Activo = dr.GetBoolean(5);
                    parque.FechaCreacion = dr.GetDateTime(6);

                    lista.Add(parque);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }
            return lista;
        }

        // Método para guardar las preferencias de parques del alumno
        public bool GuardarSolicitudParques(int idSolicitud, List<int> parquesSeleccionados, string matricula)
        {
            try
            {
                conn.Open();

                // Primero eliminar selecciones previas
                string sqlDelete = "DELETE FROM SolicitudParques WHERE IdSolicitud = @IdSolicitud";
                SqlCommand cmdDelete = new SqlCommand(sqlDelete, conn);
                cmdDelete.Parameters.AddWithValue("@IdSolicitud", idSolicitud);
                cmdDelete.ExecuteNonQuery();

                // Insertar las nuevas selecciones
                for (int i = 0; i < parquesSeleccionados.Count; i++)
                {
                    string sqlInsert = @"INSERT INTO SolicitudParques (IdSolicitud, IdParque, Prioridad, FechaCreacion, Matricula) 
                                        VALUES (@IdSolicitud, @IdParque, @Prioridad, GETDATE(), @Matricula)";

                    SqlCommand cmdInsert = new SqlCommand(sqlInsert, conn);
                    cmdInsert.Parameters.AddWithValue("@IdSolicitud", idSolicitud);
                    cmdInsert.Parameters.AddWithValue("@IdParque", parquesSeleccionados[i]);
                    cmdInsert.Parameters.AddWithValue("@Prioridad", i + 1); // Prioridad basada en el orden de selección
                    cmdInsert.Parameters.AddWithValue("@Matricula", matricula);
                    cmdInsert.ExecuteNonQuery();
                }

                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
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

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@IdSolicitud", idSolicitud);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    SolicitudParque solicitudParque = new SolicitudParque();
                    solicitudParque.IdSolicitudParque = dr.GetInt32(0);
                    solicitudParque.IdSolicitud = dr.GetInt32(1);
                    solicitudParque.IdParque = dr.GetInt32(2);
                    solicitudParque.Prioridad = dr.GetInt32(3);
                    solicitudParque.FechaCreacion = dr.GetDateTime(4);
                    solicitudParque.NombreParque = dr.GetString(5);
                    solicitudParque.UbicacionParque = dr.GetString(6);

                    lista.Add(solicitudParque);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }
            return lista;
        }

        public bool UpdatePreferenciasPorSolicitud(int idSolicitud, string preferencias)
        {
            try
            {
                string sql = "UPDATE Solicitud SET Preferencias = @Preferencias WHERE IdSolicitud = @IdSolicitud";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Preferencias", preferencias ?? "");
                    cmd.Parameters.AddWithValue("@IdSolicitud", idSolicitud);
                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    return rows > 0;
                }
            }
            catch
            {
                return false;
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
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
                SqlCommand cmd = new SqlCommand("SELECT Notas FROM Solicitud WHERE IdSolicitud = @IdSolicitud", conn);
                cmd.Parameters.AddWithValue("@IdSolicitud", idSolicitud);

                conn.Open();
                object result = cmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    notas = result.ToString();
                }

                conn.Close();
            }
            catch (Exception ex)
            {
                // En caso de error, devolver cadena vacía
                notas = "";
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
            return notas;
        }

        /// <summary>
        /// Actualiza una solicitud completa: estado, preferencias (parques / cadena), observaciones y empresa (si aplica)
        /// </summary>
        public bool ActualizarSolicitudCompleta(int idSolicitud, int idEstado, string preferencias, string observaciones, string empresaColocado = null)
        {
            // Normalizar entradas
            var pref = (preferencias ?? string.Empty).Trim();
            var obs = (observaciones ?? string.Empty).Trim();
            var emp = (empresaColocado ?? string.Empty).Trim();

            // Limitar por si el esquema tiene NVARCHAR más pequeño
            if (pref.Length > 300) pref = pref.Substring(0, 300);
            if (obs.Length > 1000) obs = obs.Substring(0, 1000);
            if (emp.Length > 300) emp = emp.Substring(0, 300);

            try
            {
                using (var cn = new SqlConnection(connString))
                {
                    cn.Open();

                    // Verificar si existe la columna EmpresaColocado (evita SqlException 207)
                    bool existeEmpresaColocado = false;
                    using (var chk = new SqlCommand(
                        "SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Solicitud') AND name = 'EmpresaColocado'", cn))
                    {
                        var val = chk.ExecuteScalar();
                        existeEmpresaColocado = val != null && val != DBNull.Value;
                    }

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

                    using (var cmd = new SqlCommand(sql, cn))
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
                Debug.WriteLine("ActualizarSolicitudCompleta error: " + ex.Message);
                return false;
            }
        }

        public bool UpdateCPA(CPA cpa)
        {
            bool resultado = false;

            try
            {
                // Crear la consulta SQL directamente
                string sqlQuery = @"
            UPDATE CPA1 SET 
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

                SqlCommand cmd = new SqlCommand(sqlQuery, conn);

                // Añadir los parámetros
                cmd.Parameters.AddWithValue("@IdCPA", cpa.IdCPA);
                cmd.Parameters.AddWithValue("@Nombre", cpa.Nombre);
                cmd.Parameters.AddWithValue("@IdArea", cpa.IdArea);
                cmd.Parameters.AddWithValue("@NombreEmpresa", string.IsNullOrEmpty(cpa.NombreEmpresa) ? DBNull.Value : (object)cpa.NombreEmpresa);
                cmd.Parameters.AddWithValue("@NombreEmpresario", string.IsNullOrEmpty(cpa.NombreEmpresario) ? DBNull.Value : (object)cpa.NombreEmpresario);
                cmd.Parameters.AddWithValue("@PuestoEmpresario", string.IsNullOrEmpty(cpa.PuestoEmpresario) ? DBNull.Value : (object)cpa.PuestoEmpresario);
                cmd.Parameters.AddWithValue("@IdGrado", cpa.IdGrado);
                cmd.Parameters.AddWithValue("@IdGrupo", cpa.IdGrupo);
                cmd.Parameters.AddWithValue("@IdTurno", cpa.IdTurno);
                cmd.Parameters.AddWithValue("@IdUsuario", cpa.IdUsuario);
                cmd.Parameters.AddWithValue("@Celular", string.IsNullOrEmpty(cpa.Celular) ? DBNull.Value : (object)cpa.Celular);
                cmd.Parameters.AddWithValue("@Telefono", string.IsNullOrEmpty(cpa.Telefono) ? DBNull.Value : (object)cpa.Telefono);
                cmd.Parameters.AddWithValue("@NSS", string.IsNullOrEmpty(cpa.NSS) ? DBNull.Value : (object)cpa.NSS);
                cmd.Parameters.AddWithValue("@CURP", string.IsNullOrEmpty(cpa.CURP) ? DBNull.Value : (object)cpa.CURP);
                cmd.Parameters.AddWithValue("@CorreoElectronico", string.IsNullOrEmpty(cpa.CorreoElectronico) ? DBNull.Value : (object)cpa.CorreoElectronico);

                conn.Open();

                // Ejecutar la consulta y verificar si se actualizó alguna fila
                int filasAfectadas = cmd.ExecuteNonQuery();
                resultado = filasAfectadas > 0;

                conn.Close();
            }
            catch (Exception ex)
            {
                // Manejar la excepción (añadir logging si es necesario)
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }

            return resultado;
        }

        public bool DeleteCPA(int idCPA)
        {
            bool resultado = false;

            try
            {
                // Consulta SQL para eliminar el registro
                string sqlQuery = "DELETE FROM CPA1 WHERE IdCPA = @IdCPA";

                SqlCommand cmd = new SqlCommand(sqlQuery, conn);
                cmd.Parameters.AddWithValue("@IdCPA", idCPA);

                conn.Open();

                // Ejecutar la consulta y verificar si se eliminó alguna fila
                int filasAfectadas = cmd.ExecuteNonQuery();
                resultado = filasAfectadas > 0;

                conn.Close();
            }
            catch (Exception ex)
            {
                // Manejar la excepción (añadir logging si es necesario)
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }

            return resultado;
        }

        public int EliminarEtapa(int idindex, int etapa)
        {
            int res = 0;
            string sql = "EliminarEtapa";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@id", idindex);
            cmd.Parameters.AddWithValue("@etapa", etapa);
            conn.Open();
            res = (int)cmd.ExecuteScalar();
            conn.Close();
            return res;
        }

        public List<IndexSeguimiento> GetAllIndexSeguimiento()
        {
            List<IndexSeguimiento> lista = new List<IndexSeguimiento>();
            try
            {
                string sql = "SP_GetAllIndexSeguimiento";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                IndexSeguimiento cpa;
                while (dr.Read())
                {
                    cpa = new IndexSeguimiento();
                    cpa.Id = dr.GetInt32(0);
                    cpa.Nombre = dr.GetString(1);
                    cpa.IdUsuario = dr.GetString(2);  // Matricula
                    cpa.AsesorEmpresarial = dr.GetString(3);
                    cpa.AsesorAcademico = dr.GetString(4);
                    cpa.Paterno = dr.GetString(5);
                    cpa.Materno = dr.GetString(6);
                    cpa.FechaRegistro = dr.GetDateTime(7);
                    cpa.Grado = dr.GetString(8);
                    cpa.Grupo = dr.GetString(9);

                    lista.Add(cpa);
                    cpa = null;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error en GetAllIndexSeguimiento: " + ex.Message);
                lista = new List<IndexSeguimiento>();
            }
            finally
            {
                conn.Close();
            }
            return lista;
        }


        public List<Usuario> GetAllUsuarios()
        {
            List<Usuario> lista = new List<Usuario>();
            try
            {
                // Consulta SQL directa para obtener TODOS los usuarios
                string query = "SELECT IdUsuario, IdPerfil, Nombre, Paterno, Materno, Username, Contraseña, CorreoElectronico, IdArea, Estado, MicrosoftIdentifier FROM Usuario1";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                Usuario usuario;
                while (dr.Read())
                {
                    usuario = new Usuario();
                    usuario.IdUsuario = dr.GetInt32(0);
                    usuario.IdPerfil = dr.GetInt32(1);
                    usuario.Nombre = dr.GetString(2);
                    usuario.Paterno = dr.GetString(3);
                    usuario.Materno = dr.GetString(4);
                    usuario.Username = dr.GetString(5);
                    usuario.CorreoElectronico = dr.GetString(7);
                    usuario.IdArea = dr.GetInt32(8);

                    lista.Add(usuario);
                    usuario = null;
                }
            }
            catch (Exception ex)
            {
                // Agrega log de la excepción para debugging
                System.Diagnostics.Debug.WriteLine("Error en GetAllUsuarios: " + ex.Message);
                lista = new List<Usuario>();
            }
            finally
            {
                conn.Close();
            }
            return lista;
        }

        public List<Seguimiento> GetAllSeguimiento()
        {
            List<Seguimiento> lista = new List<Seguimiento>();
            try
            {
                // Consulta SQL directa sin filtro de área
                string query = "SELECT * FROM Seguimiento";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                Seguimiento seg;
                while (dr.Read())
                {
                    seg = new Seguimiento();
                    seg.IdSeguimiento = dr.GetInt32(0);
                    seg.IdAsesor = dr.GetInt32(1);
                    seg.CorreoElectronicoAsesor = dr.GetString(2);
                    seg.TelefonoAsesor = dr.GetString(3);
                    seg.AsesorEmpresarial = dr.GetString(4);
                    seg.CorreoElectronicoEmpresario = dr.GetString(5);
                    seg.TelefonoEmpresario = dr.GetString(6);
                    seg.Proyecto = dr.GetString(7);
                    seg.Objetivo = dr.GetString(8);
                    seg.Descripcion = dr.GetString(9);
                    seg.FechaRegistro = dr.GetDateTime(10);
                    seg.IdUsuario = dr.GetString(11);
                    seg.Nombre = dr.GetString(12);

                    lista.Add(seg);
                    seg = null;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error en GetAllSeguimiento: " + ex.Message);
                lista = new List<Seguimiento>();
            }
            finally
            {
                conn.Close();
            }
            return lista;
        }

        public List<Asesor> GetAllAsesores()
        {
            List<Asesor> lista = new List<Asesor>();
            try
            {
                // Consulta SQL directa sin filtro de área
                string query = "SELECT * FROM Asesores";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                Asesor ase;
                while (dr.Read())
                {
                    ase = new Asesor();
                    ase.IdAsesor = dr.GetInt32(0);
                    ase.Nombre = dr.GetString(1);
                    ase.Paterno = dr.GetString(2);
                    ase.Materno = dr.GetString(3);
                    ase.Telefono = dr.GetString(4);
                    ase.CorreoElectronico = dr.GetString(5);
                    ase.Username = dr.GetString(6);
                    ase.Password1 = dr.GetString(7);
                    ase.IdArea = dr.GetInt32(8);

                    lista.Add(ase);
                    ase = null;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error en GetAllAsesores: " + ex.Message);
                lista = new List<Asesor>();
            }
            finally
            {
                conn.Close();
            }
            return lista;
        }

        public List<FirmaSelloArea> GetFirmasSellosArea()
        {
            List<FirmaSelloArea> lista = new List<FirmaSelloArea>();

            try
            {
                SqlCommand cmd = new SqlCommand("SP_GetFirmaSelloArea", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                FirmaSelloArea f;
                while (dr.Read())
                {
                    f = new FirmaSelloArea();
                    f.IdFirmaSello = dr.GetInt32(0);
                    f.IdArea = dr.GetInt32(1);
                    f.RutaFirma = dr.IsDBNull(2) ? null : dr.GetString(2);
                    f.RutaSello = dr.IsDBNull(3) ? null : dr.GetString(3);
                    f.FirmaTop = dr.GetDouble(4);
                    f.FirmaLeft = dr.GetDouble(5);
                    f.FirmaHeight = dr.GetDouble(6);
                    f.SelloTop = dr.GetDouble(7);
                    f.SelloLeft = dr.GetDouble(8);
                    f.SelloHeight = dr.GetDouble(9);
                    f.Activo = dr.GetBoolean(10);
                    f.UltimaModificacion = dr.GetDateTime(11);
                    f.UsuarioModifico = dr.IsDBNull(12) ? null : dr.GetString(12);

                    lista.Add(f);
                }
            }
            catch (Exception ex)
            {
                lista = new List<FirmaSelloArea>();
                // puedes loguear el error si es necesario
            }
            finally
            {
                conn.Close();
            }

            return lista;
        }

        public FirmaSelloArea GetFirmaSelloAreaByIdArea(int idArea)
        {
            FirmaSelloArea f = null;

            try
            {
                SqlCommand cmd = new SqlCommand("SP_GetFirmaSelloAreaByIdArea", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdArea", idArea);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    f = new FirmaSelloArea();
                    f.IdFirmaSello = dr.GetInt32(0);
                    f.IdArea = dr.GetInt32(1);
                    f.RutaFirma = dr.IsDBNull(2) ? null : dr.GetString(2);
                    f.RutaSello = dr.IsDBNull(3) ? null : dr.GetString(3);
                    f.FirmaTop = dr.GetDouble(4);
                    f.FirmaLeft = dr.GetDouble(5);
                    f.FirmaHeight = dr.GetDouble(6);
                    f.SelloTop = dr.GetDouble(7);
                    f.SelloLeft = dr.GetDouble(8);
                    f.SelloHeight = dr.GetDouble(9);
                    f.Activo = dr.GetBoolean(10);
                    f.UltimaModificacion = dr.GetDateTime(11);
                    f.UsuarioModifico = dr.IsDBNull(12) ? null : dr.GetString(12);
                }
            }
            catch (Exception ex)
            {
                f = null;
            }
            finally
            {
                conn.Close();
            }

            return f;
        }

        public void SaveFirmaSelloArea(FirmaSelloArea f)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SP_SaveFirmaSelloArea", conn);
                cmd.CommandType = CommandType.StoredProcedure;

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

                conn.Open();
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                // manejar/loguear
            }
            finally
            {
                conn.Close();
            }
        }
    }
}