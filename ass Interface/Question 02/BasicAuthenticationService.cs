using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ass_Interface.Question_02
{
    internal class BasicAuthenticationService : IAuthenticationService
    {
        private string _username="omar";
        private string _password="123456";
        private string _role = "manager";

        public string Username { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
        public void AuthenticateUser()
        {
            if (Username == _username && Password == _password)
            {
                Console.WriteLine("True");
            }
            else
            {
                Console.WriteLine("False");
            }
        }

        public void AuthorizeUser()
        {
            if (Role == _role)
            {
                Console.WriteLine("True");
            }
            else
            {
                Console.WriteLine("False");
            }
        }
    }
}
