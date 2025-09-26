using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Data.DTOs
{
    public class AuthResponseDto
    {
        public Token Tokens { get; set; }
        public UserDto User { get; set; }
    }

}
