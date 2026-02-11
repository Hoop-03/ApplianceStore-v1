using ApplianceStore.Models.Dto;

namespace ApplianceStore.DL.Interfaces
{
    public interface IClientRepository
    {
        void AddClient(Client client);

        void DeleteClient(Guid id);

        List<Client> GetAllClients();
        
        Client? GetById(Guid id);
    }
}
