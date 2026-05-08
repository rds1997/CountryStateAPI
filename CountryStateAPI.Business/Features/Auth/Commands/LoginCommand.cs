using CountryStateAPI.Business.Features.Auth.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryStateAPI.Business.Features.Auth.Commands
{
    public class LoginCommand:IRequest<LoginResponseDto>
    {
        public string Username { get; set; }

        public string Password { get; set; }
    }
}
