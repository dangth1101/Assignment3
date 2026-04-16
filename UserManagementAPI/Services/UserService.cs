using UserManagementAPI.Models;

namespace UserManagementAPI.Services;

/// <summary>
/// In-memory user store simulating a database layer.
/// Provides CRUD operations with validation-safe access patterns.
/// </summary>
public class UserService
{
    private readonly List<User> _users = new();
    private int _nextId = 1;

    public IReadOnlyList<User> GetAll() => _users.AsReadOnly();

    public User? GetById(int id) => _users.FirstOrDefault(u => u.Id == id);

    public User Create(User user)
    {
        user.Id = _nextId++;
        user.CreatedAt = DateTime.UtcNow;
        _users.Add(user);
        return user;
    }

    public User? Update(int id, User updated)
    {
        var existing = GetById(id);
        if (existing is null) return null;

        existing.Name = updated.Name;
        existing.Email = updated.Email;
        existing.Department = updated.Department;
        return existing;
    }

    public bool Delete(int id)
    {
        var user = GetById(id);
        if (user is null) return false;
        _users.Remove(user);
        return true;
    }

    public bool EmailExists(string email, int? excludeId = null) =>
        _users.Any(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)
                        && u.Id != excludeId);
}
