using July17.Enums;
using System.ComponentModel.DataAnnotations;

namespace July17.DTOs
{
    public class CreateGearDTO
    {
        //
        [Required( ErrorMessage = "The name of the gear is required" )]
        [StringLength( 75 , MinimumLength = 3 , ErrorMessage = "Character length must be between 3 and 75" )]
        public string Name { get; set; } = string.Empty;
        //

        [Required(ErrorMessage = "The price is required")]
        [Range(1, 99999, ErrorMessage = "Price needs to be greater then 0")]
        public decimal PurchasePrice { get; set; }
        //

        //
        [Required( ErrorMessage = "The number of years is required" )]
        [Range( 1 , 99999 , ErrorMessage = "Number of years need to be greater then or equal to 0" )]
        public int YearsOwned { get; set; }
        //

        public GearCategory Category { get; set; }
    }
}
