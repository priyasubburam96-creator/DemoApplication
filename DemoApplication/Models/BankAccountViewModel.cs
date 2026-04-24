using System.ComponentModel.DataAnnotations;

namespace DemoApplication.Models
{
    public class BankAccountViewModel
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        [Display(Name = "Account Name")]
        public required string AccountName { get; set; }

        [Required]
        [MaxLength(50)]
        [Display(Name = "Account Number")]
        public required string AccountNumber { get; set; }

        [Required]
        [MaxLength(100)]
        [Display(Name = "Bank Name")]
        public required string BankName { get; set; }

        [MaxLength(50)]
        [Display(Name = "IFSC Code")]
        public string? IFSCCode { get; set; }

        [MaxLength(50)]
        [Display(Name = "Branch Name")]
        public string? BranchName { get; set; }

        [Required]
        [Display(Name = "Account Type")]
        public required string AccountType { get; set; }

        [Display(Name = "Balance")]
        public decimal Balance { get; set; } = 0;

        [MaxLength(50)]
        [Display(Name = "Currency")]
        public required string Currency { get; set; } = "USD";

        public bool IsActive { get; set; } = true;

        public bool IsPrimary { get; set; } = false;
    }
}
