namespace ApplianceStore.Models.Requests
{
    public class AddApplianceRequest
    {
        public string Model { get; set; } = string.Empty;

        public int Year { get; set; }

        public decimal BasePrice { get; set; }
    }
}
