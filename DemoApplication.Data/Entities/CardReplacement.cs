using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DemoApplication.Data.Entities
{
    public class CardReplacement
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public required int UserId { get; set; }

        [Required]
        [MaxLength(100)]
        [Display(Name = "Card Holder Name")]
        public required string CardHolderName { get; set; }

        [Required]
        [MaxLength(50)]
        [Display(Name = "Card Number (Last 4 digits)")]
        public required string CardNumberLast4 { get; set; }

        [Required]
        [MaxLength(100)]
        [Display(Name = "Bank Name")]
        public required string BankName { get; set; }

        [Required]
        [Display(Name = "Card Type")]
        public required string CardType { get; set; }

        [Required]
        [Display(Name = "Replacement Reason")]
        public required string ReplacementReason { get; set; }

        [MaxLength(500)]
        [Display(Name = "Additional Notes")]
        public string? AdditionalNotes { get; set; }

        [Required]
        [Display(Name = "Request Status")]
        public required string RequestStatus { get; set; } = "Pending";

        [Display(Name = "Address for Card Delivery")]
        [MaxLength(500)]
        public required string DeliveryAddress { get; set; }

        [MaxLength(20)]
        [Display(Name = "Contact Phone")]
        public required string ContactPhone { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        // Navigation property
        [ForeignKey(nameof(UserId))]
        public virtual User? User { get; set; }
    }
}
