using CountryStateAPI.Entity.Models;
using CountryStateAPI.Repository.Context;
using CountryStateAPI.Repository.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryStateAPI.Repository.UnitTestCase.Repositories
{
    public class StateRepositoryTests
    {
        private ApplicationDbContext GetDbContext()
        {
            var options =
                new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task AddAsync_Should_Add_State()
        {
            // Arrange
            var context = GetDbContext();

            var repository = new StateRepository(context);

            var state = new State
            {
                Name = "Punjab",
                CountryId = 1
            };

            // Act
            await repository.AddAsync(state);

            // Assert
            var result = await context.States.FirstOrDefaultAsync();

            result.Should().NotBeNull();
            result!.Name.Should().Be("Punjab");
        }
    }
}
