using July17.Enums;

namespace July17.DTOs
{
    public class DepreciatedValueDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal PurchasePrice { get; set; }
        public int YearsOwned { get; set; }
        public GearCategory Category { get; set; }
        public decimal DepreciatedPrice { get; set; }

    }
}
