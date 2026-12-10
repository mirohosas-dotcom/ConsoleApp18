
using System;
using System.Text.RegularExpressions;

namespace ConsoleApp17
{
    interface IValidator
    {
        bool Validate();
    }

    class PasswordValidator : IValidator
    {
        public string Password { get; set; }

        public PasswordValidator(string password)
        {
            Password = password;
        }

        public bool Validate()
        {
            return Password.Length >= 8 &&
                   Regex.IsMatch(Password, "[A-Z]") &&
                   Regex.IsMatch(Password, "[0-9]");
        }
    }

    class EmailValidator : IValidator
    {
        public string Email { get; set; }

        public EmailValidator(string email)
        {
            Email = email;
        }

        public bool Validate()
        {
            return Regex.IsMatch(Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }
    }

    internal class Program5
    {
        static void Main(string[] args)
        {
            PasswordValidator password = new PasswordValidator("Hello123");

            EmailValidator email = new EmailValidator("test@gmail.com");

            Console.WriteLine("Пароль правильний: " + password.Validate());

            Console.WriteLine("Пошта правильна: " + email.Validate());
        }
    }
}
