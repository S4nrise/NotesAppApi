using NotesAppApi.Abstract;
using NotesAppApi.Enum;
using NotesAppApi.Models;
using NotesAppApi.Storage;
using NotesAppApi.Voult;

namespace NotesAppApi.NoteRepository
{
    public class NoteRepository(
        NotesStorage notesStorage,
        UserStorage userStorage,
        ICounterIdService<Note> idService,
        IDateTimeProvider dateTimeProvider) : INoteRepository
    {
        public Note CreateNote(string title, string? description)
        {
            if (CheckAuth())
            {
                var note = new Note(idService.IncreaseAndGetCounterId(), title, description, userStorage.AuthUser, dateTimeProvider.UtcNow);
                notesStorage.notes.Add(note);

                return note;
            }
            else throw new UnauthorizedAccessException("Not authorized");
        }

        public void ToggleCopletenesNote(int id)
        {
            var note = GetNoteById(id);
            notesStorage.notes.Remove(note);
            notesStorage.notes.Add(new Note(//Ну это конечно брух, а не решение.
                note.Id,
                note.Title,
                note.Description,
                note.UserOwns,
                dateTimeProvider.UtcNow,
                !note.IsCompleted
                ));
        }

        public void DeleteNote(int id)
        {
            notesStorage.notes.Remove(GetNoteById(id));
        }

        public List<Note> GetAllNotes()
        {
            return notesStorage.notes;
        }

        public Note GetNoteById(int id)
        {
            var note = notesStorage.notes.FirstOrDefault(x => x.Id == id);
            if (note is null)
            {
                throw new KeyNotFoundException($"Note {id} not found");
            }
            else return note;
        }

        private bool CheckAuth() => userStorage.AuthUser is not null ? true : false;

        public void UpdateNote(int id, string title, string? description, NotesPriority? notesPriority)
        {
            var note = GetNoteById(id);
            notesStorage.notes.Remove(note);
            notesStorage.notes.Add(new Note(
                note.Id,
                title is null ? note.Title : title,
                description is null ? note.Description : description,
                note.UserOwns,
                dateTimeProvider.UtcNow,
                note.IsCompleted,
                notesPriority is null ? note.NotesPriority : notesPriority.Value
                ));
        }
    }
}