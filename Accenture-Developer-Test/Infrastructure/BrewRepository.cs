namespace Accenture_Developer_Test.Infrastructure
{
    public class BrewRepository : IBrewRepository
    {
        int _count = 0;

        public int IncrementOrderCount()
        {
            return Interlocked.Increment(ref _count);
        }
    }
}
