using IdentityAPI.Models;

namespace IdentityAPI.Repositories;

public class InMemoryUserRepo : IUserRepo
{
    // UserId skal matche seed data i MemberService
    private readonly List<UserAccount> _users =
    [
        new("trainer-1", "trainer1", BCrypt.Net.BCrypt.HashPassword("Trainer123!"), "trainer"),
        new("member-1",  "member1",  BCrypt.Net.BCrypt.HashPassword("Member123!"),  "member"),
        new("member-2",  "member2",  BCrypt.Net.BCrypt.HashPassword("Member123!"),  "member")
    ];

    public UserAccount? ValidateUser(string userName, string password)
    {
        var user = _users.FirstOrDefault(u =>
            u.UserName.Equals(userName, StringComparison.OrdinalIgnoreCase));

        return user is not null && BCrypt.Net.BCrypt.Verify(password, user.PasswordHash)
            ? user
            : null;
    }
}