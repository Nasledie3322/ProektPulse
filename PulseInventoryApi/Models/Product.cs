namespace PulseInventoryApi.Models
{
    public class Product
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";

        public string Description { get; set; } = "";

        public decimal Price { get; set; }

        public int StockQuantity { get; set; }

        public int? WarehouseId { get; set; }
        public Warehouse? Warehouse { get; set; }
        public string? ImageUrl { get; set; }
        public System.Collections.Generic.List<StockHistory> StockHistories { get; set; } = new();
        public System.Collections.Generic.List<Discount> Discounts { get; set; } = new();
    }
}
