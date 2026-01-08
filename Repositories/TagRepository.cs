using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PetsTudo.Data;
using PetsTudo.Models;

namespace PetsTudo.Repositories
{
    public class TagRepository : ITagRepository
    {
        private readonly AppDbContext _context;
        public TagRepository(AppDbContext context) => _context = context;

        public Task<Tag?> GetByNameAsync(string name) =>
            _context.Tags.FirstOrDefaultAsync(t => t.nome == name);

        public Task AddAsync(Tag tag)
        {
            _context.Tags.Add(tag);
            return _context.SaveChangesAsync();
        }
    }
}
