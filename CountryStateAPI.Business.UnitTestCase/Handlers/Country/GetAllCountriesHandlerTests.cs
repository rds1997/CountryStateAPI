using CountryStateAPI.Business.DTOs;
using CountryStateAPI.Business.Features.Country.Handlers;
using CountryStateAPI.Business.Features.Country.Queries;
using CountryStateAPI.Repository.Interfaces;
using FluentAssertions;
using Moq;

namespace CountryStateAPI.Business.UnitTestCase.Handlers.Country
{
    public class GetAllCountriesHandlerTests
    {
        private readonly Mock<ICountryRepository> _countryRepositoryMock;

        public GetAllCountriesHandlerTests()
        {
            _countryRepositoryMock =
                new Mock<ICountryRepository>();
        }

        [Fact]
        public async Task Handle_Should_Return_All_Countries()
        {
            // Arrange

            var countries = new List<Entity.Models.Country>
            {
                new Entity.Models.Country
                {
                    Id = 1,
                    Name = "India",
                    Code = "IN",
                    States = new List<Entity.Models.State>
                    {
                        new Entity.Models.State
                        {
                            Id = 1,
                            Name = "Punjab"
                        }
                    }
                },
                new Entity.Models.Country
                {
                    Id = 2,
                    Name = "USA",
                    Code = "US"
                }
            };

            _countryRepositoryMock.Setup(x => x.GetAllAsync()).ReturnsAsync(countries);

            var handler = new GetAllCountriesHandler(_countryRepositoryMock.Object);

            var query = new GetAllCountriesQuery();

            // Act

            var result =await handler.Handle(query,CancellationToken.None);

            // Assert

            result.Should().NotBeNull();

            result.Should().HaveCount(2);

            result.First().Name.Should().Be("India");

            result.First().States.Should().HaveCount(1);

            _countryRepositoryMock.Verify(x => x.GetAllAsync(),Times.Once);
        }
    }
}