namespace APIGroove.Helpers
{
    public interface IPasswordHasher
    {
        string Hash(string password);
        bool Verify(string? storedPassword, string providedPassword);
        bool ShouldRehash(string? storedPassword, string providedPassword);
    }
}
