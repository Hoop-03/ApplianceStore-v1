using ApplianceStore.BL.Interfaces;
using ApplianceStore.DL.Interfaces;
using ApplianceStore.Models.Dto;

namespace ApplianceStore.BL.Services
{
    internal class ApplianceCrudService : IApplianceCrudService
    {
        private readonly IApplianceRepository _applianceRepository;

        public ApplianceCrudService(IApplianceRepository applianceRepository)
        {
            _applianceRepository = applianceRepository;
        }

        public void AddAppliance(Appliance appliance)
        {
            if (appliance == null) return;

            if (appliance?.Id == null || appliance.Id == Guid.Empty)
            {
                appliance!.Id = Guid.NewGuid();
            }

            _applianceRepository.AddAppliance(appliance);
        }

        public void DeleteAppliance(Guid id)
        {
            _applianceRepository.DeleteAppliance(id);
        }

        public List<Appliance> GetAllAppliances()
        {
            return _applianceRepository.GetAllAppliances();
        }

        public Appliance? GetById(Guid id)
        {
            return _applianceRepository.GetById(id);
        }
    }
}
