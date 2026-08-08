using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TravelBooking.Infra.Models;

public partial class BusOperator
{
    [Key]
    public int OperatorId { get; set; }

    public int UserId { get; set; }

    [StringLength(100)]
    public string OperatorName { get; set; } = null!;

    [StringLength(20)]
    public string? Phone { get; set; }

    [StringLength(255)]
    public string? Address { get; set; }

    [StringLength(20)]
    public string? Status { get; set; }

    [InverseProperty(nameof(Bus.Operator))]
    public virtual ICollection<Bus> Buses { get; set; }
        = new List<Bus>();
}