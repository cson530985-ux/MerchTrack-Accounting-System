using System.ComponentModel.DataAnnotations;

namespace MerchTrack.Models
{
    public class Vendor
    {
        [Key]
        public int VendorId { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Vendor Name")]
        public string VendorName { get; set; } = string.Empty;  // Changed from Name

        [StringLength(200)]
        [Display(Name = "Contact Person")]
        public string? ContactPerson { get; set; }

        [EmailAddress]
        [StringLength(100)]
        public string? Email { get; set; }

        [Phone]
        [StringLength(20)]
        public string? Phone { get; set; }

        [StringLength(300)]
        public string? Address { get; set; }

        [Display(Name = "Active")]
        public bool IsActive { get; set; } = true;

        // REMOVE this line if it exists:
        // public virtual ICollection<AccountsPayable> Payables { get; set; }
    }
}