using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryStateAPI.Business.Features.Auth.DTOs
{
    internal class LoginRequestDto
    {
        public string Username { get; set; }

        public string Password { get; set; }
    }
}
