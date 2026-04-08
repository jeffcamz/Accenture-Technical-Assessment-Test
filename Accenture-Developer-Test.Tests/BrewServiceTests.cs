using Accenture_Developer_Test.Application.Services;
using Accenture_Developer_Test.Domain.Enums;
using Accenture_Developer_Test.Infrastructure;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accenture_Developer_Test.Tests
{
    public class BrewServiceTests
    {
        private readonly Mock<IBrewRepository> _repoMock = new();
        private readonly Mock<IDateTimeProviderRepository> _dateMock = new();

        private BrewService CreateSut() => new(_repoMock.Object, _dateMock.Object);

        [Fact]
        public void Brew_OnAprilFirst()
        {
            _dateMock.Setup(d => d.Now)
                .Returns(new DateTimeOffset(2025, 4, 1, 12, 0, 0, TimeSpan.Zero));

            var result = CreateSut().Brew();

            Assert.Equal(BrewStatus.IsTeapot, result.Status);
            _repoMock.Verify(r => r.IncrementOrderCount(), Times.Never);
        }

        [Fact]
        public void Brew_OnFifthCall()
        {
            _dateMock.Setup(d => d.Now)
                .Returns(DateTimeOffset.Now);

            _repoMock.Setup(r => r.IncrementOrderCount()).Returns(5);

            var result = CreateSut().Brew();

            Assert.Equal(BrewStatus.OutOfCoffee, result.Status);
        }

        [Fact]
        public void Brew_Success()
        {
            _dateMock.Setup(d => d.Now)
                .Returns(DateTimeOffset.Now);

            _repoMock.Setup(r => r.IncrementOrderCount()).Returns(1);

            var result = CreateSut().Brew();

            Assert.Equal(BrewStatus.Ready, result.Status);
            Assert.Equal("Your piping hot coffee is ready", result.Message);
            Assert.NotNull(result.Prepared);
        }
    }
}
