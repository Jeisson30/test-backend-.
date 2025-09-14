using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using RealEstate.Infrastructure.Models;

namespace RealEstate.Infrastructure.Data
{
    public class MongoContext
    {
        private readonly IMongoDatabase _db;
        private readonly string _collectionName;

        public MongoContext(IOptions<MongoDbSettings> options)
        {
            var settings = options.Value;
            var client = new MongoClient(settings.ConnectionString);
            _db = client.GetDatabase(settings.DatabaseName);
            _collectionName = settings.CollectionName ?? "properties";
        }

        public IMongoCollection<Property> Properties => _db.GetCollection<Property>(_collectionName);
    }
}

