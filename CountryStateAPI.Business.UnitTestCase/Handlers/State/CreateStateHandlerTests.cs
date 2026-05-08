using CountryStateAPI.Business.Features.State.Commands;
using CountryStateAPI.Business.Features.State.Handlers;
using CountryStateAPI.Repository.Interfaces;
using FluentAssertions;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryStateAPI.Business.UnitTestCase.Handlers.State
{
    public class CreateStateHandlerTests
    {
        private readonly Mock<IStateRepository> _stateRepositoryMock;

        public CreateStateHandlerTests()
        {
            _stateRepositoryMock = new Mock<IStateRepository>();
        }

        [Fact]
        public async Task Handle_Should_Create_State_And_Return_Id()
        {
            // Arrange
            var command = new CreateStateCommand
            {
                Name = "Maharashtra",
                CountryId = 1
            };

            _stateRepositoryMock
                .Setup(x => x.AddAsync(It.IsAny<Entity.Models.State>()))
                .Returns(Task.CompletedTask);

            var handler =
                new CreateStateHandler(_stateRepositoryMock.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            _stateRepositoryMock.Verify(
                x => x.AddAsync(It.IsAny<Entity.Models.State>()),
                Times.Once);

            result.Should().BeGreaterThanOrEqualTo(0);
        }
    }
}
