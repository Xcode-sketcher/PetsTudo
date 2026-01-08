using System.Threading.Tasks;
using PetsTudo.Models;

namespace PetsTudo.Repositories
{
    public interface ITagRepository
    {
        Task<Tag?> GetByNameAsync(string name);
        Task AddAsync(Tag tag);
    }
}
