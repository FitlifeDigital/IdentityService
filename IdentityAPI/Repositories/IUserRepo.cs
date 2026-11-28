using IdentityAPI.Models;

namespace IdentityAPI.Repositories;

public interface IUserRepo
{
    UserAccount? ValidateUser(string userName, string password);
}