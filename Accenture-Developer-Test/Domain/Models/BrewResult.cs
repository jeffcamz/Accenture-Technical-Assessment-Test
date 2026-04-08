using Accenture_Developer_Test.Domain.Enums;

namespace Accenture_Developer_Test.Domain.Models
{
    public class BrewResult
    {
        public BrewStatus Status { get; set; }
        public string? Message { get; set; }
        public DateTimeOffset? Prepared { get; set; }
    }
}
