namespace Accenture_Developer_Test.Infrastructure
{
    public class DateTimeProviderRepository : IDateTimeProviderRepository
    {
        public DateTimeOffset Now => DateTimeOffset.Now;
    }
}
