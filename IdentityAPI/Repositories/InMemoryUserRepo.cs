using IdentityAPI.Models;

namespace IdentityAPI.Repositories;

/// <summary>
/// In-memory brugerlager til PoC'en med præoprettede testbrugere (én træner og to medlemmer).
/// </summary>
public class InMemoryUserRepo : IUserRepo
{
    // Faste GUID'er, som stemmer overens med seed-data i MemberService og TrainingPlanService,
    // så JWT-tokenets "sub"-claim passer direkte på tværs af alle microservices i PoC-flowet.
    public static readonly Guid Trainer1Id = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid Member1Id = Guid.Parse("22222222-2222-2222-2222-222222222222");
    public static readonly Guid Member2Id = Guid.Parse("33333333-3333-3333-3333-333333333333");

    // Adgangskoder gemmes aldrig i klartekst (beskyttelse af data i hvile),
    // men hashes med automatisk salt via BCrypt ved opstart.
    private readonly List<UserAccount> _users =
    [
        new(Trainer1Id, "trainer1", BCrypt.Net.BCrypt.HashPassword("Trainer123!"), "trainer"),
        new(Member1Id,  "member1",  BCrypt.Net.BCrypt.HashPassword("Member123!"),  "member"),
        new(Member2Id,  "member2",  BCrypt.Net.BCrypt.HashPassword("Member123!"),  "member")
    ];

    /// <summary>
    /// Slår brugeren op (case-insensitivt) og verificerer kodeordet mod den lagrede BCrypt-hash.
    /// Returnerer null, hvis brugeren ikke findes, eller hvis kodeordet ikke matcher.
    /// </summary>
    public UserAccount? ValidateUser(string userName, string password)
    {
        var user = _users.FirstOrDefault(u =>
            u.UserName.Equals(userName, StringComparison.OrdinalIgnoreCase));

        return user is not null && BCrypt.Net.BCrypt.Verify(password, user.PasswordHash)
            ? user
            : null;
    }
}