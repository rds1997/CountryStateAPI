using CountryStateAPI.Business.Features.Country.Commands;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryStateAPI.Business.Validators.Country
{
    public class CreateCountryValidator : AbstractValidator<CreateCountryCommand>
    {
        public CreateCountryValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Country name is required.")
                .MaximumLength(100);

            RuleFor(x => x.Code)
                .NotEmpty()
                .WithMessage("Country code is required.")
                .MaximumLength(10);
        }
    }
}
