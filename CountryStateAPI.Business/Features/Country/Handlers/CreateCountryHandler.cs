using CountryStateAPI.Business.Features.Country.Commands;
using CountryStateAPI.Repository.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CountryStateAPI.Entity.Models;

namespace CountryStateAPI.Business.Features.Country.Handlers
{
    public class CreateCountryHandler: IRequestHandler<CreateCountryCommand, int>
    {
        private readonly ICountryRepository _countryRepository;

        public CreateCountryHandler(ICountryRepository countryRepository)
        {
            _countryRepository = countryRepository;
        }

        public async Task<int> Handle(CreateCountryCommand request,CancellationToken cancellationToken)
        {
            var country = new CountryStateAPI.Entity.Models.Country
            {
                Name = request.Name,
                Code = request.Code
            };

            await _countryRepository.AddAsync(country);

            return country.Id;
        }
    }
}
