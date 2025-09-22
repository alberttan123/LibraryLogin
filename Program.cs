// usage: in command prompt while in LibraryLogin folder -> "dotnet run"

using System.Text;

namespace LibraryLogin
{
    class Program
    {
        static void Main(string[] args)
        {
            const int MaxAttempts = 3;
            int attempts = 0;

            Console.WriteLine("Library Management System Login");

            while (attempts < MaxAttempts)
            {
                Console.Write("\nEnter username: ");
                string username = (Console.ReadLine() ?? string.Empty).Trim();

                Console.Write("Enter password: ");
                string password = ReadPassword(); // hides input

                // Validate inputs
                var userErrors = ValidateUsername(username);
                var passErrors = ValidatePassword(password);

                bool userOk = userErrors.Count == 0;
                bool passOk = passErrors.Count == 0;

                if (userOk && passOk)
                {
                    Console.WriteLine("\nLogin successful. Welcome!");
                    return;
                }

                attempts++;
                Console.WriteLine("\nLogin failed due to:");

                if (!userOk)
                {
                    foreach (var err in userErrors)
                        Console.WriteLine($" - Username: {err}");
                }

                if (!passOk)
                {
                    foreach (var err in passErrors)
                        Console.WriteLine($" - Password: {err}");
                }

                int remaining = MaxAttempts - attempts;
                if (remaining > 0)
                    Console.WriteLine($"\nPlease try again. Attempts remaining: {remaining}");
            }

            Console.WriteLine("\nMaximum attempts exceeded. Please contact the IT department to reset your password.");
        }

        /// Username rules:
        /// - Starts with a letter
        /// - Only letters and/or digits
        /// - At least 4 characters long
        static List<string> ValidateUsername(string username)
        {
            var errors = new List<string>();

            if (username.Length < 4)
                errors.Add("must be at least 4 characters long.");

            if (username.Length > 0 && !char.IsLetter(username[0]))
                errors.Add("must start with a letter (A–Z or a–z).");

            // Check for any non-alphanumeric characters
            bool hasInvalidChar = false;
            foreach (char c in username)
            {
                if (!char.IsLetterOrDigit(c))
                {
                    hasInvalidChar = true;
                    break;
                }
            }
            if (hasInvalidChar)
                errors.Add("can only contain letters and digits (no spaces or symbols).");

            return errors;
        }

        /// Password rules:
        /// - At least 6 characters long
        /// - Contains at least one uppercase letter
        /// - Contains at least one digit
        static List<string> ValidatePassword(string password)
        {
            var errors = new List<string>();

            if (password.Length < 6)
                errors.Add("must be at least 6 characters long.");

            bool hasUpper = false, hasDigit = false;
            foreach (char c in password)
            {
                if (char.IsUpper(c)) hasUpper = true;
                if (char.IsDigit(c)) hasDigit = true;
            }

            if (!hasUpper) errors.Add("must include at least one uppercase letter.");
            if (!hasDigit) errors.Add("must include at least one digit.");

            return errors;
        }

        /// Reads a password from the console without echoing characters.
        /// Backspace supported. Enter ends input.
        static string ReadPassword()
        {
            var pass = new StringBuilder();
            while (true)
            {
                var key = Console.ReadKey(intercept: true);

                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    break;
                }

                if (key.Key == ConsoleKey.Backspace)
                {
                    if (pass.Length > 0)
                    {
                        pass.Remove(pass.Length - 1, 1);
                        // erase last * from console
                        Console.Write("\b \b");
                    }
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    pass.Append(key.KeyChar);
                    Console.Write('*');
                }
            }

            return pass.ToString();
        }
    }
}