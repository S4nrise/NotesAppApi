using NotesAppApi.Abstract;
using NotesAppApi.Enum;
using NotesAppApi.Storage;

namespace NotesAppApi.Route
{
    public static class RouteNotes
    {
        public static void EndpointsNotes(this IEndpointRouteBuilder app)
        {
            var noteGroup = app.MapGroup("/notes");
            noteGroup.MapPost("/new", CreateNote);
            noteGroup.MapPut("/{id}/update", UpdateNote);
            noteGroup.MapDelete("/{id}/delete", DeleteNote);
            noteGroup.MapGet("{id}", GetNoteById);
            noteGroup.MapGet("/all", GetAllNotes);
            noteGroup.MapPut("/{id}/toggleCompletnes", ToggleCompletenesNote);
        }

        private static IResult CreateNote(string title, string description, INoteRepository noteRepository, UserStorage userStorage)
        {
            return userStorage.AuthUser is null ? Results.Unauthorized() : Results.Ok(noteRepository.CreateNote(title, description));
        }

        private static IResult UpdateNote(int id, string? title, string? description, NotesPriority notesPriority, INoteRepository noteRepository)
        {
            noteRepository.UpdateNote(id, title, description, notesPriority);
            return Results.Ok();
        }

        private static IResult DeleteNote(int id, INoteRepository noteRepository)
        {
            noteRepository.DeleteNote(id);
            return Results.Ok();
        }

        private static IResult GetNoteById(int id, INoteRepository noteRepository)
        {
            return Results.Ok(noteRepository.GetNoteById(id));
        }

        private static IResult GetAllNotes(INoteRepository noteRepository)
        {
            return Results.Json(noteRepository.GetAllNotes());
        }

        private static IResult ToggleCompletenesNote(int id, INoteRepository noteRepository)
        {
            noteRepository.ToggleCopletenesNote(id);
            return Results.Ok();
        }
    }
}