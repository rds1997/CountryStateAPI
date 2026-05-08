using CountryStateAPI.Business.Features.State.Commands;
using CountryStateAPI.Business.Validators.State;
using FluentValidation.TestHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryStateAPI.Business.UnitTestCase.Validators.State
{
    public class CreateStateValidatorTests
    {
        private readonly CreateStateValidator _validator;

        public CreateStateValidatorTests()
        {
            _validator = new CreateStateValidator();
        }

        [Fact]
        public void Should_Have_Error_When_Name_Is_Empty()
        {
            var model = new CreateStateCommand
            {
                Name = "",
                CountryId = 1
            };

            var result = _validator.TestValidate(model);

            result.ShouldHaveValidationErrorFor(x => x.Name);
        }

        [Fact]
        public void Should_Have_Error_When_CountryId_Is_Invalid()
        {
            var model = new CreateStateCommand
            {
                Name = "Delhi",
                CountryId = 0
            };

            var result = _validator.TestValidate(model);

            result.ShouldHaveValidationErrorFor(x => x.CountryId);
        }
    }
}
