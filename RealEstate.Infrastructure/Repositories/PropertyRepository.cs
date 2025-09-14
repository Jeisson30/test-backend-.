using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using MongoDB.Bson;
using RealEstate.Infrastructure.Data;
using RealEstate.Infrastructure.Models;
using Microsoft.Extensions.Options;

namespace RealEstate.Infrastructure.Repositories
{
    public class PropertyFilter
    {
        public string? Name { get; set; }
        public string? Address { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }

    public class PropertyRepository : IPropertyRepository
    {
        private readonly IMongoCollection<Property> _collection;

        // Inyectamos IOptions<MongoDbSettings> para inicializar conexión
        public PropertyRepository(IOptions<MongoDbSettings> options)
        {
            var settings = options.Value;
            var client = new MongoClient(settings.ConnectionString);
            var db = client.GetDatabase(settings.DatabaseName);
            var collectionName = string.IsNullOrWhiteSpace(settings.CollectionName) ? "properties" : settings.CollectionName;
            _collection = db.GetCollection<Property>(collectionName);
        }

        public async Task<IEnumerable<Property>> GetAsync(PropertyFilter filter)
        {
            var builder = Builders<Property>.Filter;
            var filters = new List<FilterDefinition<Property>>();

            if (!string.IsNullOrWhiteSpace(filter.Name))
                filters.Add(builder.Regex(p => p.Name, new BsonRegularExpression(filter.Name, "i")));

            if (!string.IsNullOrWhiteSpace(filter.Address))
                filters.Add(builder.Regex(p => p.Address, new BsonRegularExpression(filter.Address, "i")));

            if (filter.MinPrice.HasValue)
                filters.Add(builder.Gte(p => p.Price, filter.MinPrice.Value));

            if (filter.MaxPrice.HasValue)
                filters.Add(builder.Lte(p => p.Price, filter.MaxPrice.Value));

            var final = filters.Any() ? builder.And(filters) : builder.Empty;
            var skip = (filter.Page - 1) * filter.PageSize;

            return await _collection.Find(final).Skip(skip).Limit(filter.PageSize).ToListAsync();
        }

        public async Task<Property?> GetByIdAsync(string id) =>
            await _collection.Find(p => p.Id == id).FirstOrDefaultAsync();

        public async Task CreateAsync(Property property) =>
            await _collection.InsertOneAsync(property);

        public async Task UpdateAsync(Property property) =>
            await _collection.ReplaceOneAsync(p => p.Id == property.Id, property);

        public async Task DeleteAsync(string id) =>
            await _collection.DeleteOneAsync(p => p.Id == id);
    }
}
