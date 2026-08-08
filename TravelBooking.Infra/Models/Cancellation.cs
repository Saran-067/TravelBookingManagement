using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TravelBooking.Infra.Models;

[Index(
    nameof(TransactionId),
    Name = "UQ_Cancellations_RefundTransactionId",
    IsUnique = true)]
public partial class Cancellation
{
    [Key]
    public int CancellationId { get; set; }

    public int BookingId { get; set; }

    [StringLength(255)]
    public string? CancelReason { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal? RefundAmount { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancellationDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? RefundDate { get; set; }

    [StringLength(20)]
    public string Status { get; set; }
        = "Requested";

    [StringLength(50)]
    public string? RefundMethod { get; set; }

    [StringLength(100)]
    public string? TransactionId { get; set; }

    [ForeignKey(nameof(BookingId))]
    [InverseProperty(nameof(Booking.Cancellations))]
    public virtual Booking Booking { get; set; }
        = null!;
}
