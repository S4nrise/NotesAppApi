using NotesAppApi.Abstract;
using NotesAppApi.Models;

namespace NotesAppApi.Voult
{
    public class NotesStorage(IDateTimeProvider timeProvider)
    {
        public List<Note> notes = new List<Note>()
        {
            new Note(1,"Pervayua zametka", "Nebolshoe opisanie", new User(1, "Sanya"), timeProvider.UtcNow),
            new Note(2,"Вторая заметка", null, new User(2, "Petr"), timeProvider.UtcNow)
        };
    }
}