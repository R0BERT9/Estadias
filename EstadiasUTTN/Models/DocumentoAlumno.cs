using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Threading.Tasks;

namespace EstadiasUTTN.Models
{
    public class DocumentoAlumno
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonElement("matricula")]
        public string Matricula { get; set; }

        [BsonElement("nombreAlumno")]
        public string NombreAlumno { get; set; }

        [BsonElement("tipoDocumento")]
        public string TipoDocumento { get; set; }

        [BsonElement("nombreArchivo")]
        public string NombreArchivo { get; set; }

        [BsonElement("rutaArchivo")]
        public string RutaArchivo { get; set; }

        [BsonElement("fechaSubida")]
        public DateTime FechaSubida { get; set; }

        [BsonElement("tamanoArchivo")]
        public long TamanoArchivo { get; set; }

        [BsonElement("extension")]
        public string Extension { get; set; }

        [BsonElement("estado")]
        public string Estado { get; set; }

        [BsonElement("aceptador por")]
        public string AceptadorPor { get; set; }
    }
}