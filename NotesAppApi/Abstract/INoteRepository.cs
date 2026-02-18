using NotesAppApi.Enum;
using NotesAppApi.Models;

namespace NotesAppApi.Abstract
{
    public interface INoteRepository
    {
        public Note CreateNote(string title, string? description);
        public void UpdateNote(int id, string title, string? description, NotesPriority? notesPriority);
        public void DeleteNote(int id);
        public Note GetNoteById(int id);
        public List<Note> GetAllNotes();
        public void ToggleCopletenesNote(int id);
    }
}