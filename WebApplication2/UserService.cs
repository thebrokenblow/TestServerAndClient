namespace WebApplication2;

public class UserService
{
    private readonly List<User> _users;
    private int _nextId = 1;

    public UserService(List<User> users)
    {
        _users = users;

        InitializeTestData();
    }

    private void InitializeTestData()
    {
        _users.AddRange(
        [
            new User { Id = _nextId++, Name = "Иван Петров", Email = "ivan.petrov@example.com", Age = 30 },
            new User { Id = _nextId++, Name = "Мария Сидорова", Email = "maria.sidorova@example.com", Age = 25 },
            new User { Id = _nextId++, Name = "Петр Иванов", Email = "petr.ivanov@example.com", Age = 35 },
            new User { Id = _nextId++, Name = "Анна Смирнова", Email = "anna.smirnova@example.com", Age = 28 },
            new User { Id = _nextId++, Name = "Алексей Козлов", Email = "alexey.kozlov@example.com", Age = 42 }
        ]);
    }

    public List<User> GetAll()
    {
        return _users;
    }

    public User? GetById(int id)
    {
        return _users.FirstOrDefault(u => u.Id == id);
    }

    public void Create(User user)
    {
        user.Id = _nextId++;
        _users.Add(user);
    }

    public void Update(int id, User updatedUser)
    {
        var existingUser = GetById(id);

        existingUser.Name = updatedUser.Name;
        existingUser.Email = updatedUser.Email;
        existingUser.Age = updatedUser.Age;
    }

    public void Delete(int id)
    {
        var user = GetById(id);

        if (user != null)
        {
            _users.Remove(user);
        }
    }
}