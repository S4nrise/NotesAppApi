namespace NotesAppApi.Abstract
{
    public interface ICounterIdService<T>
    {
        int IncreaseAndGetCounterId();
    }
}
