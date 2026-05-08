using CountryStateAPI.Business.DTOs;
using CountryStateAPI.Business.Features.Country.Queries;
using CountryStateAPI.Repository.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryStateAPI.Business.Features.Country.Handlers
{
    public class GetAllCountriesHandler : IRequestHandler<GetAllCountriesQuery, IEnumerable<CountryDto>>
    {
        private readonly ICountryRepository _countryRepository;

        public GetAllCountriesHandler(ICountryRepository countryRepository)
        {
            _countryRepository = countryRepository;
        }

        public async Task<IEnumerable<CountryDto>> Handle(GetAllCountriesQuery request,CancellationToken cancellationToken)
        {
            var countries = await _countryRepository.GetAllAsync();

            return countries.Select(x => new CountryDto
            {
                Id = x.Id,
                Name = x.Name,
                Code = x.Code,
                States = x.States.Select(s => new StateSummaryDto
                {
                    Id = s.Id,
                    Name = s.Name
                }).ToList()
            });
        }
    }
}
