using IdentityAPI.Models;

namespace IdentityAPI.Repositories;

/// <summary>
/// Kontrakt for opslag og validering af brugerkonti.
/// Udskiller dataadgang fra controlleren, så brugerlageret kan mockes i unit tests og udskiftes senere.
/// </summary>
public interface IUserRepo
{
    UserAccount? ValidateUser(string userName, string password);
}