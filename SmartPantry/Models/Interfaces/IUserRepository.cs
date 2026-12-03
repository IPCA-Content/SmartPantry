using SmartPantry.Models.Entities;

namespace SmartPantry.Models.Interfaces
{
    public interface IUserRepository
    {
        List<User> ListUsers();
        bool CreateUser(string username, string password);
    }
}
