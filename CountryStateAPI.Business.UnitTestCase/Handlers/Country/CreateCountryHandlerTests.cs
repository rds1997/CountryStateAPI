using CountryStateAPI.Business.Features.Country.Commands;
using CountryStateAPI.Business.Features.Country.Handlers;
using CountryStateAPI.Entity.Models;
using CountryStateAPI.Repository.Interfaces;
using FluentAssertions;
using Moq;

namespace CountryStateAPI.Business.UnitTestCase.Handlers.Country
{
    public class CreateCountryHandlerTests
    {
        private readonly Mock<ICountryRepository> _countryRepositoryMock;

        public CreateCountryHandlerTests()
        {
            _countryRepositoryMock = new Mock<ICountryRepository>();
        }

        [Fact]
        public async Task Handle_Should_Create_Country_And_Return_Id()
        {
            // Arrange
            var command = new CreateCountryCommand
            {
                Name = "India",
                Code = "IN"
            };

            _countryRepositoryMock
                .Setup(x => x.AddAsync(It.IsAny<Entity.Models.Country>()))
                .Returns(Task.CompletedTask);

            var handler =
                new CreateCountryHandler(_countryRepositoryMock.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            _countryRepositoryMock.Verify(
                x => x.AddAsync(It.IsAny<Entity.Models.Country>()),
                Times.Once);

            result.Should().BeGreaterThanOrEqualTo(0);
        }
    }
}