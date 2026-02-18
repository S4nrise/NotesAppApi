using NotesAppApi.Abstract;

namespace NotesAppApi.Services
{
    public class CounterIdService<T>(List<T> collection) : ICounterIdService<T> where T : IHasId
    {
        private int _counterId = collection.Count > 0 ? collection.Max(x => x.Id) : 0;

        public int IncreaseAndGetCounterId()
        {
            return ++_counterId;
        }
    }
}