using Accenture_Developer_Test.Domain.Enums;
using Accenture_Developer_Test.Domain.Models;
using Accenture_Developer_Test.Infrastructure;

namespace Accenture_Developer_Test.Application.Services
{
    public class BrewService : IBrewService
    {
        private readonly IBrewRepository _repository;
        private readonly IDateTimeProviderRepository _dateTimeProvider;

        public BrewService(IBrewRepository repository, IDateTimeProviderRepository dateTimeProvider)
        {
            _repository = repository;
            _dateTimeProvider = dateTimeProvider;
        }

        public BrewResult Brew()
        {
            var now = _dateTimeProvider.Now;

            if (now.Month == 4 && now.Day == 1)
                return new BrewResult { Status = BrewStatus.IsTeapot };

            var count = _repository.IncrementOrderCount();

            if (count % 5 == 0)
                return new BrewResult {Status= BrewStatus.OutOfCoffee, };

            return new BrewResult
            {
                Status = BrewStatus.Ready,
                Message = "Your piping hot coffee is ready",
                Prepared = now,
            };
        }
    }
}
