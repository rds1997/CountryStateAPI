using CountryStateAPI.Business.Features.State.Commands;
using CountryStateAPI.Repository.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryStateAPI.Business.Features.State.Handlers
{
    public class CreateStateHandler : IRequestHandler<CreateStateCommand, int>
    {
        private readonly IStateRepository _stateRepository;

        public CreateStateHandler(IStateRepository stateRepository)
        {
            _stateRepository = stateRepository;
        }

        public async Task<int> Handle(
            CreateStateCommand request,
            CancellationToken cancellationToken)
        {
            var state = new CountryStateAPI.Entity.Models.State
            {
                Name = request.Name,
                CountryId = request.CountryId
            };

            await _stateRepository.AddAsync(state);

            return state.Id;
        }
    }
}
