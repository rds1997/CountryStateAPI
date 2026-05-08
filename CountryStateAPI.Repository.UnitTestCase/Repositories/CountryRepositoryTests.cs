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
    public class CountryRepositoryTests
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
        public async Task AddAsync_Should_Add_Country()
        {
            // Arrange

            var context = GetDbContext();

            var repository =
                new CountryRepository(context);

            var country = new Country
            {
                Name = "India",
                Code = "IN"
            };

            // Act

            await repository.AddAsync(country);

            // Assert

            var countries =
                await context.Countries.ToListAsync();

            countries.Should().HaveCount(1);

            countries.First().Name.Should().Be("India");
        }

        [Fact]
        public async Task GetAllAsync_Should_Return_All_Countries()
        {
            // Arrange

            var context = GetDbContext();

            context.Countries.AddRange(
                new Country
                {
                    Name = "India",
                    Code = "IN"
                },
                new Country
                {
                    Name = "USA",
                    Code = "US"
                });

            await context.SaveChangesAsync();

            var repository =
                new CountryRepository(context);

            // Act

            var result =
                await repository.GetAllAsync();

            // Assert

            result.Should().HaveCount(2);
        }
    }
}
