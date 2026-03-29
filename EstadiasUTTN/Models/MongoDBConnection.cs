using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Threading.Tasks;

namespace EstadiasUTTN.Models
{
    // Clase de conexión a MongoDB
    public class MongoDBConnection
    {
        private readonly IMongoDatabase _database;
        private readonly string _connectionString;
        private readonly string _databaseName;

        public MongoDBConnection()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["MongoDB"].ConnectionString;
            _databaseName = "AdministracionAlumno";

            var client = new MongoClient(_connectionString);
            _database = client.GetDatabase(_databaseName);
        }

        // Propiedad para acceder a la colección de documentos
        public IMongoCollection<DocumentoAlumno> Documentos =>
            _database.GetCollection<DocumentoAlumno>("Documentos");

        // Métodos de operaciones CRUD
        public async Task<List<DocumentoAlumno>> ObtenerTodosLosDocumentosAsync()
        {
            return await Documentos.Find(_ => true).ToListAsync();
        }

        public async Task<List<DocumentoAlumno>> ObtenerDocumentosPorMatriculaAsync(string matricula)
        {
            return await Documentos.Find(doc => doc.Matricula == matricula).ToListAsync();
        }

        public async Task<DocumentoAlumno> ObtenerDocumentoPorIdAsync(string id)
        {
            return await Documentos.Find(doc => doc.Id == id).FirstOrDefaultAsync();
        }

        public async Task<DocumentoAlumno> ObtenerDocumentoPorTipoYMatriculaAsync(string tipoDocumento, string matricula)
        {
            return await Documentos.Find(doc => doc.TipoDocumento == tipoDocumento && doc.Matricula == matricula)
                                  .FirstOrDefaultAsync();
        }

        public async Task InsertarDocumentoAsync(DocumentoAlumno documento)
        {
            await Documentos.InsertOneAsync(documento);
        }


        public void InsertarDocumentoAlumno(DocumentoAlumno doc)
        {
            Documentos.InsertOne(doc);
        }

        public async Task ActualizarDocumentoAsync(string id, DocumentoAlumno documento)
        {
            await Documentos.ReplaceOneAsync(doc => doc.Id == id, documento);
        }

        public async Task ActualizarEstadoDocumentoAsync(string id, string nuevoEstado)
        {
            var filtro = Builders<DocumentoAlumno>.Filter.Eq(doc => doc.Id, id);
            var actualizacion = Builders<DocumentoAlumno>.Update.Set(doc => doc.Estado, nuevoEstado);
            await Documentos.UpdateOneAsync(filtro, actualizacion);
        }

        public async Task EliminarDocumentoAsync(string id)
        {
            await Documentos.DeleteOneAsync(doc => doc.Id == id);
        }

        public async Task<List<DocumentoAlumno>> ObtenerDocumentosPorEstadoAsync(string estado)
        {
            return await Documentos.Find(doc => doc.Estado == estado).ToListAsync();
        }

        public async Task<List<DocumentoAlumno>> ObtenerDocumentosPorTipoAsync(string tipoDocumento)
        {
            return await Documentos.Find(doc => doc.TipoDocumento == tipoDocumento).ToListAsync();
        }

        public void EliminarDocumentoAlumno(string matricula, string tipoDocumento)
        {
            var coleccion = _database.GetCollection<DocumentoAlumno>("Documentos");
            var filtro = Builders<DocumentoAlumno>.Filter.Eq(x => x.Matricula, matricula) &
                         Builders<DocumentoAlumno>.Filter.Eq(x => x.TipoDocumento, tipoDocumento);
            coleccion.DeleteOne(filtro);
        }


        // Método para verificar la conexión
        public async Task<bool> VerificarConexionAsync()
        {
            try
            {
                await _database.RunCommandAsync((Command<BsonDocument>)"{ping:1}");
                return true;
            }
            catch
            {
                return false;
            }
        }
    }

    // Clase estática para facilitar el acceso a la conexión
    public static class MongoHelper
    {
        private static MongoDBConnection _instance;

        public static MongoDBConnection Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new MongoDBConnection();
                }
                return _instance;
            }
        }
    }
}
