using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace PetsTudo.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<PetsTudo.Models.Usuario> Usuarios { get; set; }
        public DbSet<PetsTudo.Models.Produto> Produtos { get; set; }
        public DbSet<PetsTudo.Models.Pets> Pets { get; set; }
    }
}