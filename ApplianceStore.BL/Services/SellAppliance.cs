using ApplianceStore.BL.Interfaces;
using ApplianceStore.DL.Interfaces;
using ApplianceStore.Models.Responses;

namespace ApplianceStore.BL.Services
{
    public class SellAppliance : ISellAppliance
    {
        private readonly IApplianceCrudService _applianceCrudService;
        private readonly IClientRepository _clientRepository;

        public SellAppliance(IApplianceCrudService applianceCrudService, IClientRepository clientRepository)
        {
            _applianceCrudService = applianceCrudService;
            _clientRepository = clientRepository;
        }

        public Models.Responses.SellAppliance Sell(Guid applianceId, Guid clientId)
        {
            var appliance = _applianceCrudService.GetById(applianceId);

            var client = _clientRepository.GetById(clientId);

            if (appliance == null || client == null)
            {
                throw new ArgumentException($"Appliance with ID {applianceId} not found.");
            }

            var price = appliance.BasePrice - client.Discount;

            return new Models.Responses.SellAppliance
            {
                Price = price,
                Appliance = appliance,
                Client = client
            };
        }

    }
}
