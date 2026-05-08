using CountryStateAPI.Business.Features.State.Commands;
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
    public class StateControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;

        public StateControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
        }

        [Fact]
        public async Task Create_Should_Return_Ok()
        {
            // Arrange
            var command = new CreateStateCommand
            {
                Name = "Haryana",
                CountryId = 1
            };

            _mediatorMock
                .Setup(x => x.Send(command, default))
                .ReturnsAsync(1);

            var controller =
                new StateController(_mediatorMock.Object);

            // Act
            var result = await controller.CreateState(command);

            // Assert
            result.Should().BeOfType<OkObjectResult>();
        }
    }
}
