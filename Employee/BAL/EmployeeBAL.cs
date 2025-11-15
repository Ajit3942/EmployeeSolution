using Employee.DAL;
using Employee.Models;
using System.Security.Cryptography;
using Employee.DAL;
using Employee.Models;
using System;
using System.Security.Cryptography;

namespace Employee.BAL
{
    public class EmployeeBAL
    {
        private readonly EmployeeDAL _employeeDAL;
        public EmployeeBAL(EmployeeDAL employeeDAL)
        {
            _employeeDAL = employeeDAL;
        }

        public int RegisterEmployee(EmployeeRequestDTO emp)
        {
            if (string.IsNullOrEmpty(emp.Name))
                throw new ArgumentException("Employee name is required.");

            if (string.IsNullOrEmpty(emp.Email))
                throw new ArgumentException("Email is required.");
            if (string.IsNullOrEmpty(emp.RoleId))
                throw new ArgumentException("Role is required");
            if (string.IsNullOrEmpty(emp.Password))
                throw new ArgumentException("password is required");

            // Hash the password (PBKDF2) before passing to DAL
            emp.Password = HashPassword(emp.Password);

            return _employeeDAL.RegisterEmployee(emp);
        }

        // New: authenticate a user by email + plain-text password.
        // Returns the employee DTO (with Password cleared) on success; throws on failure.
        public EmployeeRequestDTO LoginEmployee(string email, string password)
        {
            if (string.IsNullOrEmpty(email))
                throw new ArgumentException("Email is required.");
            if (string.IsNullOrEmpty(password))
                throw new ArgumentException("Password is required.");

            var stored = _employeeDAL.GetEmployeeByEmail(email);
            if (stored == null || string.IsNullOrEmpty(stored.Password))
                throw new UnauthorizedAccessException("Invalid email or password.");

            if (!VerifyPassword(password, stored.Password))
                throw new UnauthorizedAccessException("Invalid email or password.");

            // Clear password before returning
            stored.Password = string.Empty;
            return stored;
        }

        // Format used for storage: {iterations}.{base64Salt}.{base64Hash}
        private static string HashPassword(string password)
        {
            const int iterations = 100_000;
            const int saltSize = 16; // 128-bit
            const int hashSize = 32; // 256-bit

            byte[] salt = RandomNumberGenerator.GetBytes(saltSize);
            using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256);
            byte[] hash = pbkdf2.GetBytes(hashSize);

            string saltB64 = Convert.ToBase64String(salt);
            string hashB64 = Convert.ToBase64String(hash);

            return $"{iterations}.{saltB64}.{hashB64}";
        }

        private static bool VerifyPassword(string password, string stored)
        {
            if (string.IsNullOrEmpty(stored))
                return false;

            var parts = stored.Split('.');
            if (parts.Length != 3)
                return false;

            if (!int.TryParse(parts[0], out int iterations))
                return false;

            byte[] salt;
            byte[] storedHash;
            try
            {
                salt = Convert.FromBase64String(parts[1]);
                storedHash = Convert.FromBase64String(parts[2]);
            }
            catch
            {
                return false;
            }

            using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256);
            byte[] computedHash = pbkdf2.GetBytes(storedHash.Length);

            return CryptographicOperations.FixedTimeEquals(computedHash, storedHash);
        }
    }
}