namespace SmartIndustry.SoapService.Models
{
    public class InventoryPart
    {
        public string PartCode { get; set; } = null!;
        public string? Name { get; set; }
        public int StockQuantity { get; set; }
        public decimal? Price { get; set; }
    }
}