using System.ComponentModel.DataAnnotations;

namespace July17.DTOs
{
    public class UpdateGearDTO
    {
        //
        [Required(ErrorMessage = "The purchase price is required")]
        [Range( 1 , 99999 , ErrorMessage = "Price needs to be greater then 0" )]
        public decimal PurchasePrice { get; set; }
        //
        //
        [Required( ErrorMessage = "The number of years is required" )]
        [Range( 1 , 99999 , ErrorMessage = "Number of years need to be greater then or equal to 0" )]
        public int YearsOwned { get; set; }
        //
    }
}
