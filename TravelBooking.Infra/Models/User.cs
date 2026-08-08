using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TravelBooking.Infra.Models;

[Index(
    nameof(Email),
    Name = "UQ__Users__A9D1053444F90E1E",
    IsUnique = true)]
public partial class User
{
    [Key]
    public int UserId { get; set; }

    public int RoleId { get; set; }

    [StringLength(100)]
    public string Name { get; set; } = null!;

    [StringLength(100)]
    public string Email { get; set; } = null!;

    [StringLength(20)]
    public string Phone { get; set; } = null!;

    [StringLength(255)]
    public string PasswordHash { get; set; } = null!;

    [StringLength(20)]
    public string? Gender { get; set; }

    [StringLength(255)]
    public string? Address { get; set; }

    public bool IsActive { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreatedDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? UpdatedDate { get; set; }

    [InverseProperty(nameof(Booking.User))]
    public virtual ICollection<Booking> Bookings { get; set; }
        = new List<Booking>();

    [InverseProperty(nameof(Review.User))]
    public virtual ICollection<Review> Reviews { get; set; }
        = new List<Review>();

    [ForeignKey(nameof(RoleId))]
    [InverseProperty(nameof(Role.Users))]
    public virtual Role Role { get; set; } = null!;

    [InverseProperty(nameof(Schedule.Driver))]
    public virtual ICollection<Schedule> Schedules { get; set; }
        = new List<Schedule>();
}