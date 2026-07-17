using Test.Models; 

namespace Test.Services;
public class FakeUserService
{
    private readonly List<FakeUser> _users;

    public FakeUserService()
    {
        _users = new List<FakeUser>
        {
            new FakeUser { Username = "admin", Password = "admin123", Role = "Admin" },
            new FakeUser { Username = "user", Password = "user123", Role = "User" }
        };
    }

    public FakeUser? Login(string username, string password)
    {
        return _users.FirstOrDefault(u => u.Username == username && u.Password == password);
    }
}