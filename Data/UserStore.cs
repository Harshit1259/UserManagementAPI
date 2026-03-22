using UserManagementApi.Models;

namespace UserManagementApi.Data
{
    public static class UserStore
    {
        public static List<User> Users { get; } = new List<User>
        {
            new User { Id = 1, Name = "Alice", Email = "alice@example.com", Age = 25 },
            new User { Id = 2, Name = "Bob", Email = "bob@example.com", Age = 30 }
        };
    }
}
