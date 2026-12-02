using IdentityAPI.Models;

namespace IdentityAPI.Repositories;

public class InMemoryUserRepo : IUserRepo
{
    // Faste GUID'er: skal være identiske med seed data i MemberService
    public static readonly Guid Trainer1Id = Guid.Parse("3f2b8c1e-0a4d-4e6b-9c11-5d7a2b8e1f01");
    public static readonly Guid Member1Id  = Guid.Parse("7a9d4c52-1b3e-4f08-8a2c-6e5d9b1c2a02");
    public static readonly Guid Member2Id  = Guid.Parse("c1e5f7a3-9d24-4b6a-b3f0-2a8c4d6e7b03");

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