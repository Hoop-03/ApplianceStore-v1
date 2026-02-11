using ApplianceStore.Models.Responses;

namespace ApplianceStore.BL.Interfaces
{
    internal interface ISellAppliance
    {
        SellAppliance Sell(Guid applianceId, Guid clientId);
    }
}