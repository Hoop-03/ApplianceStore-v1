using ApplianceStore.DL.Interfaces;
using ApplianceStore.Models.Configurations;
using ApplianceStore.Models.Dto;
using DnsClient.Internal;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace ApplianceStore.DL.Repositories
{
    internal class ApplianceMongoRepository : IApplianceRepository
    {
        private readonly IOptionsMonitor<MongoDbConfiguration> _mongoDbConfiguration;
        private readonly ILogger<ApplianceMongoRepository> _logger;
        private readonly IMongoCollection<Appliance> _appliancesCollection;

        public ApplianceMongoRepository(
            IOptionsMonitor<MongoDbConfiguration> mongoDbConfiguration,
            ILogger<ApplianceMongoRepository> logger)
        {
            _mongoDbConfiguration = mongoDbConfiguration;
            _logger = logger;

            var customer = new MongoClient(_mongoDbConfiguration.CurrentValue.ConnectionString);

            var database = customer.GetDatabase(_mongoDbConfiguration.CurrentValue.DatabaseName);

            _appliancesCollection = database.GetCollection<Appliance>($"{nameof(Appliance)}s");
        }

        public void AddAppliance(Appliance appliance)
        {
            if (appliance == null) return;

            try
            {
                _appliancesCollection.InsertOne(appliance);
            }
            catch (Exception e)
            {
                _logger.LogError("Error adding appliance to the DB:{0}-{1}", e.Message, e.StackTrace);
            }
        }

        public void DeleteAppliance(Guid? id)
        {
            if (id == null || id == Guid.Empty) return;

            try
            {
                var result = _appliancesCollection.DeleteOne(c => c.Id == id);

                if (result.DeletedCount == 0)
                {
                    _logger.LogWarning($"No appliance found with Id: {id} to delete.");
                }
            }
            catch (Exception e)
            {
                _logger.LogError($"Error in method {nameof(DeleteAppliance)}:{e.Message}-{e.StackTrace}");
            }
        }

        public List<Appliance> GetAllAppliances()
        {
            return _appliancesCollection.Find(_ => true).ToList();
        }

        public Appliance? GetById(Guid? id)
        {
            if (id == null || id == Guid.Empty) return default;

            try
            {
                return _appliancesCollection.Find(c => c.Id == id).FirstOrDefault();
            }
            catch (Exception e)
            {
                _logger.LogError($"Error in method {nameof(GetById)}:{e.Message}-{e.StackTrace}");
            }

            return default;
        }
    }
}
