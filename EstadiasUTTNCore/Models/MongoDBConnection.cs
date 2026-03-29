using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration; // CAMBIO: Usamos Microsoft.Extensions.Configuration
using System.Threading.Tasks;

namespace EstadiasUTTNCore.Models
{
    public class MongoDBConnection
    {

        private readonly IMongoDatabase _database;

        // CAMBIO: Ahora el constructor recibe la configuración de .NET 10
        public MongoDBConnection(IConfiguration configuration)
        {
            // Lee la cadena de conexión desde appsettings.json
            var connectionString = configuration.GetSection("MongoDB:ConnectionString").Value;
            var databaseName = configuration.GetSection("MongoDB:DatabaseName").Value ?? "AdministracionAlumno";

            var client = new MongoClient(connectionString);
            _database = client.GetDatabase(databaseName);
        }

        public IMongoCollection<DocumentoAlumno> Documentos =>
            _database.GetCollection<DocumentoAlumno>("Documentos");

        // --- MÉTODOS CRUD (Se mantienen igual, ya eran asíncronos y modernos) ---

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

        public void EliminarDocumentoAlumno(string matricula, string tipoDocumento)
        {
            var filtro = Builders<DocumentoAlumno>.Filter.Eq(x => x.Matricula, matricula) &
                         Builders<DocumentoAlumno>.Filter.Eq(x => x.TipoDocumento, tipoDocumento);
            Documentos.DeleteOne(filtro);
        }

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
}