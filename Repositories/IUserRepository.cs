using System.Threading.Tasks;
using PetsTudo.Models;

namespace PetsTudo.Repositories
{
    public interface IUserRepository
    {
        Task<Usuario?> GetByEmailAsync(string email);
        Task AddAsync(Usuario usuario);
    }
}
