using ApplianceStore.Models.Dto;

namespace ApplianceStore.Models.Responses
{
    public class SellAppliance
    {
        public Appliance Appliance { get; set; }

        public Client Client { get; set; }

        public decimal Price { get; set; }
    }
}
