using NotesAppApi.Models;

namespace NotesAppApi.Abstract
{
    public interface IUserRepository
    {
        public User CreateUser(string name);
        public void DeleteUser(int id);
        public User GetUserById(int id);
        public List<User> GetAllUsers();
        public void Login(string name);
        public void Logout();
    }
}
