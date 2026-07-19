using July17.Enums;

namespace July17.Models
{
    public class StudioGear
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal PurchasePrice { get; set; }
        public int YearsOwned { get; set; }
        public GearCategory Category { get; set; }
    }
}
