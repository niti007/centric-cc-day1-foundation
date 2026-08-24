using TaskFlowApi.Models;
using TaskFlowApi.Repo;

namespace TaskFlowApi.Services;

// Thin service layer over TaskRepo. Mirrors src/services/userService.ts.
public class UserService
{
    private readonly TaskRepo _repo;

    public UserService(TaskRepo repo)
    {
        _repo = repo;
    }

    public IReadOnlyList<User> List() => _repo.ListUsers();

    public User? GetById(string id) => _repo.FindUserById(id);

    public User Create(string name, string email)
    {
        var user = new User
        {
            Id = Guid.NewGuid().ToString("N"),
            Name = name,
            Email = email,
        };
        _repo.InsertUser(user);
        return user;
    }

    public User? Update(string id, string? name, string? email)
    {
        return _repo.UpdateUser(id, user =>
        {
            if (name is not null) user.Name = name;
            if (email is not null) user.Email = email;
        });
    }

    public bool Remove(string id) => _repo.DeleteUser(id);
}
