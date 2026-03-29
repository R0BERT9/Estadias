using EstadiasUTTN.Models;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

public class MongoDbContext
{
    private readonly IMongoDatabase _database;

    public MongoDbContext()
    {
        var client = new MongoClient("mongodb://localhost:27017");
        _database = client.GetDatabase("EstadiasLogsDB");
    }

    public IMongoCollection<UsuarioLogModel> UsuarioLogs =>
        _database.GetCollection<UsuarioLogModel>("UsuarioLogs");
}
