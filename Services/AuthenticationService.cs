using System;

namespace EspacoProgredir.Services
{
    public interface IAuthenticationService
    {
        bool Login(string username, string password);
        void Logout();
    }

    public class AuthenticationService : IAuthenticationService
    {
        // Fixed credentials
        private const string VALID_USERNAME = "Adm1";
        private const string VALID_PASSWORD = "12345";

        public bool Login(string username, string password)
        {
            // Simple credential check
            return username == VALID_USERNAME && password == VALID_PASSWORD;
        }

        public void Logout()
        {
            // Cleanup if necessary
        }
    }
}
