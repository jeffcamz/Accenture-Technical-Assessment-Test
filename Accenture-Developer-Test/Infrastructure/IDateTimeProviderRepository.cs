namespace Accenture_Developer_Test.Infrastructure
{
    public interface IDateTimeProviderRepository
    {
        DateTimeOffset Now { get; }
    }
}
