using CountryStateAPI.Business.Features.State.Commands;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryStateAPI.Business.Validators.State
{
    public class CreateStateValidator
        : AbstractValidator<CreateStateCommand>
    {
        public CreateStateValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("State name is required.");

            RuleFor(x => x.CountryId)
                .GreaterThan(0)
                .WithMessage("CountryId must be greater than 0.");
        }
    }
}