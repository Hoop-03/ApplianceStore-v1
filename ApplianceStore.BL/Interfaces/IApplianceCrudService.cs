using ApplianceStore.Models.Dto;

namespace ApplianceStore.BL.Interfaces
{
    public interface IApplianceCrudService
    {
        void AddAppliance(Appliance appliance);

        void DeleteAppliance(Guid id);

        List<Appliance> GetAllAppliances();

        Appliance? GetById(Guid id);
    }
}
