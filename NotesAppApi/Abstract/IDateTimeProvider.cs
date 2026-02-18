namespace NotesAppApi.Abstract
{
    public interface IDateTimeProvider
    {
        DateTime UtcNow {  get; }
    }
}
