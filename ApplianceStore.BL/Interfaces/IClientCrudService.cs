using ApplianceStore.Models.Dto;

namespace ApplianceStore.BL.Interfaces
{
    public interface IClientCrudService
    {
        void AddClient(Client client);

        void DeleteClient(Guid id);

        List<Client> GetAllClients();
        
        Client? GetById(Guid id);
    }
}
