namespace APIGroove
{
    internal class AuthService
    {
        private ApplicationDbContext @object;
        private ApplicationDbContext object1;

        public AuthService(ApplicationDbContext @object)
        {
            this.@object = @object;
        }

        public AuthService(ApplicationDbContext object1)
        {
            this.object1 = object1;
        }
    }
}