using EHQ.Models;
using MongoDB.Driver;

namespace EHQ.Data
{
    public class ApplicationDbContext
    {
        private readonly IMongoDatabase _database;

        public ApplicationDbContext(IConfiguration configuration)
        {
            // Connects to your Atlas Cluster
            var connectionString = configuration.GetSection("MongoDbSettings:ConnectionString").Value;
            var databaseName = configuration.GetSection("MongoDbSettings:DatabaseName").Value;

            var client = new MongoClient(connectionString);
            _database = client.GetDatabase(databaseName);
        }

        // These provide access to your "Tables" (Collections)
        public IMongoCollection<Student> Students => _database.GetCollection<Student>("Students");
        public IMongoCollection<Teacher> Teachers => _database.GetCollection<Teacher>("Teachers");

        // Add other models here as needed (e.g., Users, Courses)
    }
}