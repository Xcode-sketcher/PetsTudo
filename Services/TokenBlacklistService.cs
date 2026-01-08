using System.Collections.Generic;

namespace PetsTudo.Services
{
    public class TokenBlacklistService : ITokenBlacklistService
    {
        private readonly HashSet<string> _blacklistedTokens = new HashSet<string>();

        public void AddToBlacklist(string token)
        {
            _blacklistedTokens.Add(token);
        }

        public bool IsBlacklisted(string token)
        {
            return _blacklistedTokens.Contains(token);
        }
    }
}
