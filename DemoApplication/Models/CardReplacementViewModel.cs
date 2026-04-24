using System.ComponentModel.DataAnnotations;

namespace DemoApplication.Models
{
    public class CardReplacementViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Card holder name is required")]
        [MaxLength(100, ErrorMessage = "Card holder name cannot exceed 100 characters")]
        [Display(Name = "Card Holder Name")]
        public required string CardHolderName { get; set; }

        [Required(ErrorMessage = "Card number (last 4 digits) is required")]
        [RegularExpression(@"^\d{4}$", ErrorMessage = "Please enter exactly 4 digits")]
        [MaxLength(4)]
        [Display(Name = "Card Number (Last 4 digits)")]
        public required string CardNumberLast4 { get; set; }

        [Required(ErrorMessage = "Bank name is required")]
        [MaxLength(100, ErrorMessage = "Bank name cannot exceed 100 characters")]
        [Display(Name = "Bank Name")]
        public required string BankName { get; set; }

        [Required(ErrorMessage = "Card type is required")]
        [Display(Name = "Card Type")]
        public required string CardType { get; set; }

        [Required(ErrorMessage = "Replacement reason is required")]
        [Display(Name = "Replacement Reason")]
        public required string ReplacementReason { get; set; }

        [MaxLength(500, ErrorMessage = "Additional notes cannot exceed 500 characters")]
        [Display(Name = "Additional Notes")]
        public string? AdditionalNotes { get; set; }

        [Required(ErrorMessage = "Request status is required")]
        [Display(Name = "Request Status")]
        public required string RequestStatus { get; set; } = "Pending";

        [Required(ErrorMessage = "Delivery address is required")]
        [MaxLength(500, ErrorMessage = "Delivery address cannot exceed 500 characters")]
        [Display(Name = "Address for Card Delivery")]
        public required string DeliveryAddress { get; set; }

        [Required(ErrorMessage = "Contact phone is required")]
        [Phone(ErrorMessage = "Invalid phone number")]
        [RegularExpression(@"^\+91[6-9]\d{9}$", ErrorMessage = "Phone number must be in format +91XXXXXXXXXX (10 digits starting with 6-9)")]
        [MaxLength(20)]
        [Display(Name = "Contact Phone")]
        public required string ContactPhone { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
