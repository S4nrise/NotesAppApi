using NotesAppApi.Abstract;

namespace NotesAppApi.Models
{
    public record User(int Id, string Name) : IHasId;
}