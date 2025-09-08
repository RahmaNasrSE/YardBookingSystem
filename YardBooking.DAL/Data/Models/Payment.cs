using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using YardBooking.DAL.Data.enums;
namespace YardBooking.DAL.Data.Models
{
    public class Payment
    {
        [Key]
        public int PaymentID { get; set; }

        public int BookingID { get; set; }
        [ForeignKey("BookingID")]
        public virtual Booking Booking { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Required]
        public DateTime PaymentDate { get; set; }

        [Required]
        [StringLength(50)]
        public string PaymentMethod { get; set; } // Cash, Credit Card, Bank Transfer, etc.

        [Required]
        [StringLength(20)]
        public string Status { get; set; } // Pending, Completed, Failed, Refunded

        [StringLength(100)]
        public string TransactionID { get; set; } // For online payment reference
    }
}