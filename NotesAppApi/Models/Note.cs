using NotesAppApi.Abstract;
using NotesAppApi.Enum;

namespace NotesAppApi.Models
{
    public record Note(
        int Id,
        string Title,
        string Description,
        User UserOwns,
        DateTime DateTime,
        bool IsCompleted = false,
        NotesPriority NotesPriority = NotesPriority.None
        ) : IHasId;
}