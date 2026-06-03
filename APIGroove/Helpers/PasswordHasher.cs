using APIGroove.Model;
using Microsoft.AspNetCore.Identity;

namespace APIGroove.Helpers
{
    public class PasswordHasher : IPasswordHasher
    {
        private readonly Microsoft.AspNetCore.Identity.PasswordHasher<User> _hasher = new();

        public string Hash(string password) =>
            _hasher.HashPassword(null!, password);

        public bool Verify(string? storedPassword, string providedPassword)
        {
            if (string.IsNullOrEmpty(storedPassword)) return false;

            var result = _hasher.VerifyHashedPassword(null!, storedPassword, providedPassword);
            if (result != PasswordVerificationResult.Failed)
                return true;

            return storedPassword == providedPassword;
        }

        public bool ShouldRehash(string? storedPassword, string providedPassword)
        {
            if (string.IsNullOrEmpty(storedPassword)) return false;
            if (storedPassword == providedPassword) return true;

            var result = _hasher.VerifyHashedPassword(null!, storedPassword, providedPassword);
            return result == PasswordVerificationResult.SuccessRehashNeeded;
        }
    }
}
