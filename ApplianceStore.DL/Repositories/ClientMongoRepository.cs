using ApplianceStore.DL.Interfaces;
using ApplianceStore.Models.Configurations;
using ApplianceStore.Models.Dto;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace ApplianceStore.DL.Repositories
{
    public class ClientMongoRepository : IClientRepository
    {
        private readonly IMongoCollection<Client> _clientCollection;

        public ClientMongoRepository(IOptionsMonitor<MongoDbConfiguration> config)
        {
            var client = new MongoClient(config.CurrentValue.ConnectionString);
            var database = client.GetDatabase(config.CurrentValue.DatabaseName);

            _clientCollection = database.GetCollection<Client>("Clients");
        }

        public void AddClient(Client client)
        {
            if (client == null) return;

            if (client.Id == Guid.Empty)
                client.Id = Guid.NewGuid();

            _clientCollection.InsertOne(client);
        }

        public void DeleteClient(Guid id)
        {
            if (id == Guid.Empty) return;

            _clientCollection.DeleteOne(c => c.Id == id);
        }

        public List<Client> GetAllClients()
        {
            return _clientCollection.Find(_ => true).ToList();
        }

        public Client? GetById(Guid id)
        {
            return _clientCollection.Find(c => c.Id == id).FirstOrDefault();
        }
    }
}