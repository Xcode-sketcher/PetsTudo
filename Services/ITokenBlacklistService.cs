using System.Collections.Generic;

namespace PetsTudo.Services
{
    public interface ITokenBlacklistService
    {
        void AddToBlacklist(string token);
        bool IsBlacklisted(string token);
    }
}
