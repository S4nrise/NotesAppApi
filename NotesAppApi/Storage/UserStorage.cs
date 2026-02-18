using NotesAppApi.Models;

namespace NotesAppApi.Storage
{
    public class UserStorage
    {
        public List<User> users = new List<User>()
        {
            new User(1, "Sanya"),
            new User(2, "Petr" ),
        };

        public User AuthUser { get; set; }
    }
}
