using CountryStateAPI.Business.DTOs;
using CountryStateAPI.Business.Features.Country.Queries;
using CountryStateAPI.Controller.Controllers;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryStateAPI.Controller.UnitTestCase.Controllers
{
    public class CountryControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;

        public CountryControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
        }

        [Fact]
        public async Task GetAllCountries_Should_Return_Ok_Result()
        {
            // Arrange

            var countries = new List<CountryDto>
            {
                new CountryDto
                {
                    Id = 1,
                    Name = "India",
                    Code = "IN"
                }
            };

            _mediatorMock
                .Setup(x =>
                    x.Send(
                        It.IsAny<GetAllCountriesQuery>(),
                        It.IsAny<CancellationToken>()))
                .ReturnsAsync(countries);

            var controller =
                new CountryController(_mediatorMock.Object);

            // Act

            var result =
                await controller.GetAllCountries();

            // Assert

            result.Should().BeOfType<OkObjectResult>();

            var okResult = result as OkObjectResult;

            okResult!.Value.Should().NotBeNull();

            _mediatorMock.Verify(
                x => x.Send(
                    It.IsAny<GetAllCountriesQuery>(),
                    It.IsAny<CancellationToken>()),
                Times.Once);
        }
    }
}