using IdentityAPI.Models;

namespace IdentityAPI.Repositories;

public class InMemoryUserRepo : IUserRepo
{
    public static readonly Guid Trainer1Id = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid Member1Id = Guid.Parse("22222222-2222-2222-2222-222222222222");
    public static readonly Guid Member2Id = Guid.Parse("33333333-3333-3333-3333-333333333333");

    private readonly List<UserAccount> _users =
    [
        new(Trainer1Id, "trainer1", BCrypt.Net.BCrypt.HashPassword("Trainer123!"), "trainer"),
        new(Member1Id,  "member1",  BCrypt.Net.BCrypt.HashPassword("Member123!"),  "member"),
        new(Member2Id,  "member2",  BCrypt.Net.BCrypt.HashPassword("Member123!"),  "member")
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