using NotesAppApi.Abstract;
using NotesAppApi.Models;
using NotesAppApi.Storage;

namespace NotesAppApi.NoteRepository
{
    public class UserRepository(UserStorage userStorage, ICounterIdService<User> counterIdService) : IUserRepository
    {
        private readonly UserStorage _userStorage = userStorage;

        public User CreateUser(string name)
        {
            var user = new User(counterIdService.IncreaseAndGetCounterId(), name);
            _userStorage.users.Add(user);
            return user;
        }

        public void DeleteUser(int id)//Тут да, есть прикол
                                      //что можно удалять других пользователей,
                                      //а не только того кто залогинен
        {
            var user = GetUserById(id);
            userStorage.users.Remove(user);
            userStorage.AuthUser = null;
        }

        public List<User> GetAllUsers()
        {
            return _userStorage.users;
        }

        public User GetUserById(int id)
        {
            var user = _userStorage.users.FirstOrDefault(x => x.Id == id);
            if (user is null)
            {
                throw new KeyNotFoundException($"User {id} not found");
            }
            return user;
        }

        public void Login(string name)
        {
            var user = _userStorage.users.FirstOrDefault(x => x.Name == name);
            if (user is null)
            {
                throw new KeyNotFoundException($"User {name} not found");
            }
            else _userStorage.AuthUser = user;
        }

        public void Logout()
        {
            _userStorage.AuthUser = null;
        }
    }
}