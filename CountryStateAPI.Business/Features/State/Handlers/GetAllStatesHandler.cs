using CountryStateAPI.Business.DTOs;
using CountryStateAPI.Business.Features.State.Queries;
using CountryStateAPI.Repository.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryStateAPI.Business.Features.State.Handlers
{
    public class GetAllStatesHandler : IRequestHandler<GetAllStatesQuery, IEnumerable<StateDto>>
    {
        private readonly IStateRepository _stateRepository;

        public GetAllStatesHandler(IStateRepository stateRepository)
        {
            _stateRepository = stateRepository;
        }

        public async Task<IEnumerable<StateDto>> Handle(GetAllStatesQuery request,CancellationToken cancellationToken)
        {
            var states = await _stateRepository.GetAllAsync();

            return states.Select(x => new StateDto
            {
                Id = x.Id,
                Name = x.Name,
                CountryId = x.CountryId,
                Country = new CountryDto
                {
                    Id = x.Country.Id,
                    Name = x.Country.Name,
                    Code = x.Country.Code
                }
            });
        }
    }
}