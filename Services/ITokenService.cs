using System.Threading.Tasks;
using PetsTudo.Models;

namespace PetsTudo.Services
{
    public interface ITokenService
    {
        string GerarToken(Usuario usuario);
    }
}
