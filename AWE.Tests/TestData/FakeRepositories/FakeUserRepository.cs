using AWE.DAL.Repositories.Interfaces;
using AWE.Domain.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AWE.Tests.TestData.FakeRepositories
{
    public class FakeUserRepository : IUserRepository
    {
        private readonly List<User> _users = new();

        public FakeUserRepository()
        {
            // ✅ Add a default fake user for login
            _users.Add(new User
            {
                UserId = 1,
                Username = "admin",
                PasswordHash = Hash("123") // Password is "123"
            });
        }

        public Task AddAsync(User user)
        {
            user.UserId = _users.Count + 1;
            _users.Add(user);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(int id)
        {
            var user = _users.FirstOrDefault(x => x.UserId == id);
            if (user != null)
                _users.Remove(user);
            return Task.CompletedTask;
        }

        public Task<IEnumerable<User>> GetAllAsync()
        {
            return Task.FromResult<IEnumerable<User>>(_users);
        }

        public Task<User?> GetByIdAsync(int id)
        {
            return Task.FromResult(_users.FirstOrDefault(x => x.UserId == id));
        }

        public Task<User?> GetByUsernameAsync(string username)
        {
            return Task.FromResult(_users.FirstOrDefault(x => x.Username == username));
        }

        public Task UpdateAsync(User user)
        {
            var existing = _users.FirstOrDefault(x => x.UserId == user.UserId);
            if (existing != null)
            {
                existing.Username = user.Username;
                existing.PasswordHash = user.PasswordHash;
                // Update other properties if needed
            }
            return Task.CompletedTask;
        }

        // Simple SHA256 hash for passwords
        private static string Hash(string input)
        {
            using var sha = System.Security.Cryptography.SHA256.Create();
            var bytes = sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(input));
            return System.Convert.ToBase64String(bytes);
        }
    }
}
