using CountryStateAPI.Business.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryStateAPI.Business.Features.State.Queries
{
    public class GetAllStatesQuery : IRequest<IEnumerable<StateDto>>
    {
    }
}
