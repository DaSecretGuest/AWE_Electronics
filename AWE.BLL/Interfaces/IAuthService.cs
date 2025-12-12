using AWE.Domain.Entities;
using System.Threading.Tasks;

namespace AWE.BLL.Interfaces
{
    public interface IAuthService
    {
        Task<User?> AuthenticateAsync(string username, string password);
        Task RegisterAsync(User user, string password);
    }
}
