using Client;
using System.Text;
using System.Text.Json;

class Program
{
    private static readonly HttpClient _httpClient = new();
    private const string BaseUrl = "https://localhost:7006";

    static async Task Main()
    {
        _httpClient.BaseAddress = new Uri(BaseUrl);

        await GetAllUsers();
        await CreateUser("Тестовый Пользователь", "test@example.com", 25);
        await GetAllUsers();
        await GetUserById(1);
        await UpdateUser(1, "Обновленный Имя", "updated@example.com", 26);
        await GetAllUsers();
        await DeleteUser(1);
        await GetAllUsers();

        Console.ReadLine();
    }

    static async Task GetAllUsers()
    {
        var response = await _httpClient.GetAsync("/users");
        var json = await response.Content.ReadAsStringAsync();
        var users = JsonSerializer.Deserialize<List<User>>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        Console.WriteLine(string.Join('\n', users));
    }

    static async Task CreateUser(string name, string email, int age)
    {
        Console.WriteLine("2. Создание пользователя:");
        var user = new User { Name = name, Email = email, Age = age };
        var content = new StringContent(JsonSerializer.Serialize(user), Encoding.UTF8, "application/json");

        await _httpClient.PostAsync("/users", content);
    }

    static async Task GetUserById(int id)
    {
        Console.WriteLine($"3. Получение пользователя с ID {id}:");
        var response = await _httpClient.GetAsync($"/users/{id}");
        var json = await response.Content.ReadAsStringAsync();
        var user = JsonSerializer.Deserialize<User>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        Console.WriteLine(user);
    }

    static async Task UpdateUser(int id, string name, string email, int age)
    {
        Console.WriteLine($"4. Обновление пользователя с ID {id}:");
        var user = new User { Name = name, Email = email, Age = age };
        var content = new StringContent(JsonSerializer.Serialize(user), Encoding.UTF8, "application/json");

        await _httpClient.PutAsync($"/users/{id}", content);
    }

    static async Task DeleteUser(int id)
    {
        Console.WriteLine($"5. Удаление пользователя с ID {id}:");
        await _httpClient.DeleteAsync($"/users/{id}");
    }
}