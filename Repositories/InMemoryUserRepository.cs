using System.Collections.Concurrent;
using System.Threading;
using UserManagementApi.Models;

namespace UserManagementApi.Repositories;

public class InMemoryUserRepository : IUserRepository
{
    private readonly ConcurrentDictionary<int, User> _users = new();
    private int _id = 0;

    public InMemoryUserRepository()
    {
        // Seed data
        Create(new User { Name = "Ameer", Email = "ameer@example.com", Age = 30 });
        Create(new User { Name = "Kumar", Email = "kumar@example.com", Age = 35 });
    }

    public IEnumerable<User> GetAll() => _users.Values.OrderBy(u => u.Id);

    public User? GetById(int id) => _users.TryGetValue(id, out var user) ? user : null;

    public User Create(User user)
    {
        var id = Interlocked.Increment(ref _id);
        var created = new User
        {
            Id = id,
            Name = user.Name.Trim(),
            Email = user.Email.Trim(),
            Age = user.Age
        };
        _users[id] = created;
        return created;
    }

    public bool Update(int id, User updated)
    {
        if (!_users.ContainsKey(id)) return false;

        // Keep Id stable
        updated.Id = id;
        updated.Name = updated.Name.Trim();
        updated.Email = updated.Email.Trim();

        _users[id] = updated;
        return true;
    }

    public bool Delete(int id) => _users.TryRemove(id, out _);
}
