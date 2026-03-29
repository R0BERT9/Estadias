using MongoDB.Bson;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EstadiasUTTN.Models
{
    public class UsuarioLogModel
    {
        public ObjectId Id { get; set; }
        public int IdUsuarioModificado { get; set; }
        public List<string> CamposModificados { get; set; }
        public Dictionary<string, object> ValorAnterior { get; set; }
        public Dictionary<string, object> ValorNuevo { get; set; }
        public string UsuarioQueHizoElCambio { get; set; }
        public DateTime FechaHora { get; set; }
        public string TipoDeCambio { get; set; }
    }

}