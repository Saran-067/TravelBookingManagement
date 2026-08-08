using TravelBooking.Infra.Models;

namespace TravelBooking.Infra.Interfaces
{
    public interface IRoleRepository
    {
        Task<IEnumerable<Role>> GetAllAsync();
        Task<Role?> GetByIdAsync(int id);
        Task AddAsync(Role role);
        Task UpdateAsync(Role role);
        Task DeleteAsync(int id);
        Task SaveChangesAsync();
        Task<Role?> GetByNameAsync(string roleName);
    }
}