using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TravelBooking.Infra.Models;

public partial class Payment
{
    [Key]
    public int PaymentId { get; set; }

    public int BookingId { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal Amount { get; set; }

    [StringLength(50)]
    public string? PaymentMethod { get; set; }

    [StringLength(100)]
    public string? TransactionId { get; set; }

    [StringLength(20)]
    public string? PaymentStatus { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? PaymentDate { get; set; }

    [ForeignKey(nameof(BookingId))]
    [InverseProperty(nameof(Booking.Payments))]
    public virtual Booking Booking { get; set; } = null!;
}
