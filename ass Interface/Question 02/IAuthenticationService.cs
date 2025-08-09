using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ass_Interface.Question_02
{
    internal interface IAuthenticationService
    {
        string Username { get; set; }
        string Password { get; set; }
        string Role { get; set; }
        void AuthenticateUser();
        void AuthorizeUser();
    }
}
