using NotesAppApi.Abstract;

namespace NotesAppApi.Services
{
    public class DateTimeProvider : IDateTimeProvider
    {
        public DateTime UtcNow => DateTime.UtcNow;
    }
}
