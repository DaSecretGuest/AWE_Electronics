using AWE.BLL.Interfaces;
using AWE.DAL.Repositories.Interfaces;
using AWE.Domain.Entities;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace AWE.BLL.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepo;
        public AuthService(IUserRepository userRepo) => _userRepo = userRepo;

        public async Task RegisterAsync(User user, string password)
        {
            // very simple example: check if username exists
            var existing = await _userRepo.GetByUsernameAsync(user.Username);
            if (existing != null)
                throw new System.InvalidOperationException("Username already exists.");

            user.PasswordHash = Hash(password);
            await _userRepo.AddAsync(user);
        }

        public async Task<User?> AuthenticateAsync(string username, string password)
        {
            var user = await _userRepo.GetByUsernameAsync(username);
            if (user == null) return null;

            var hashed = Hash(password);
            if (user.PasswordHash != hashed) return null;

            return user;
        }

        private static string Hash(string input)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
            return Convert.ToBase64String(bytes);
        }
    }
}
