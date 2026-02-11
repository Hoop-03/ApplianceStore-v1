using ApplianceStore.DL.Interfaces;
using ApplianceStore.DL.LocalDb;
using ApplianceStore.Models.Dto;

namespace ApplianceStore.DL.Repositories
{
    internal class ClientLocalRepository : IClientRepository
    {
        public void AddClient(Client appliance)
        {
            AppliancesDb.Clients.Add(appliance);
        }

        public void DeleteClient(Guid id)
        {
            AppliancesDb.Clients.RemoveAll(c => c.Id == id);
        }

        public List<Client> GetAllClients()
        {
            return AppliancesDb.Clients;
        }

        public Client? GetById(Guid id)
        {
            return AppliancesDb.Clients
                .FirstOrDefault(c =>
                    c.Id == id);
        }
    }
}
