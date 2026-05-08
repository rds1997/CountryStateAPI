using CountryStateAPI.Business.Features.Country.Commands;
using CountryStateAPI.Business.Validators.Country;
using FluentValidation.TestHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryStateAPI.Business.UnitTestCase.Validators.Country
{
    public class CreateCountryValidatorTests
    {
        private readonly CreateCountryValidator _validator;

        public CreateCountryValidatorTests()
        {
            _validator = new CreateCountryValidator();
        }

        [Fact]
        public void Should_Have_Error_When_Name_Is_Empty()
        {
            // Arrange
            var command = new CreateCountryCommand
            {
                Name = "",
                Code = "IN"
            };

            // Act
            var result = _validator.TestValidate(command);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.Name);
        }

        [Fact]
        public void Should_Have_Error_When_Code_Is_Empty()
        {
            // Arrange
            var command = new CreateCountryCommand
            {
                Name = "India",
                Code = ""
            };

            // Act
            var result = _validator.TestValidate(command);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.Code);
        }

        [Fact]
        public void Should_Not_Have_Error_When_Data_Is_Valid()
        {
            // Arrange
            var command = new CreateCountryCommand
            {
                Name = "India",
                Code = "IN"
            };

            // Act
            var result = _validator.TestValidate(command);

            // Assert
            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}