using ApplianceStore.Models.Dto;

namespace ApplianceStore.DL.Interfaces
{
    public interface IApplianceRepository
    {
        void AddAppliance(Appliance appliance);

        void DeleteAppliance(Guid? id);

        List<Appliance> GetAllAppliances();

        Appliance? GetById(Guid? id);
    }
}
