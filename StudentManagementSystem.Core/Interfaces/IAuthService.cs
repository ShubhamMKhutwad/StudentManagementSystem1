using System.Threading.Tasks;

namespace StudentManagementSystem.Core.Interfaces
{
    public interface IAuthService
    {
        Task<string> AuthenticateAsync(string username, string password);
        Task<bool> RegisterUserAsync(string username, string password, string role);
    }
}