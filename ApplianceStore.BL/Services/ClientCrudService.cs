using ApplianceStore.BL.Interfaces;
using ApplianceStore.DL.Interfaces;
using ApplianceStore.Models.Dto;

namespace ApplianceStore.BL.Services
{
    internal class ClientCrudService : IClientCrudService
    {
        private readonly IClientRepository _clientRepository;

        public ClientCrudService(IClientRepository clientRepository)
        {
            _clientRepository = clientRepository;
        }

        public void AddClient(Client client)
        {
            if (client == null) return;

            if (client?.Id == null || client.Id == Guid.Empty)
            {
                client!.Id = Guid.NewGuid();
            }

            _clientRepository.AddClient(client);
        }

        public void DeleteClient(Guid id)
        {
            _clientRepository.DeleteClient(id);
        }

        public List<Client> GetAllClients()
        {
            return _clientRepository.GetAllClients();
        }

        public Client? GetById(Guid id)
        {
            return _clientRepository.GetById(id);
        }
    }
}