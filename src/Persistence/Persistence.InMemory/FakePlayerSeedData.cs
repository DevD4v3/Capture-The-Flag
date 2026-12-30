namespace Persistence.InMemory;

internal static class FakePlayerSeedData
{
    /// <summary>
    /// Password Text: 123456
    /// This password is for test purposes only.
    /// </summary>
    private const string Password = "$2a$10$60QnEiafBCLfVBMfQkExVeolyBxVHWcSQKTvkxVJj9FUozRpRP/GW";

    public static Dictionary<int, FakePlayer> Create()
    {
        FakePlayer[] players =
        [
            new("Admin_Player", Password)
            {
                RoleId = RoleId.Admin,
                RankId = RankId.Noob,
                SkinId = 146
            },
            new("Moderator_Player", Password)
            {
                RoleId = RoleId.Moderator,
                RankId = RankId.Noob,
                SkinId = 146
            },
            new("VIP_Player", Password)
            {
                RoleId = RoleId.VIP,
                RankId = RankId.Noob,
                SkinId = 146
            },
            new("Basic_Player", Password)
            {
                RoleId = RoleId.Basic,
                RankId = RankId.Noob,
                SkinId = 146
            },
            new("Basic_Player(2)", Password)
            {
                RoleId = RoleId.Basic,
                RankId = RankId.SemiAdvance,
                TotalKills = 150,
                MaxKillingSpree = 10,
                SkinId = 131
            },
            new("Basic_Player(3)", Password)
            {
                RoleId = RoleId.Basic,
                RankId = RankId.SemiAdvance,
                TotalKills = 160,
                MaxKillingSpree = 15,
                SkinId = 140
            },
            new("Basic_Player(4)", Password)
            {
                RoleId = RoleId.Basic,
                RankId = RankId.SemiAdvance,
                TotalKills = 170,
                MaxKillingSpree = 20,
                SkinId = 137
            },
            new("Basic_Player(5)", Password)
            {
                RoleId = RoleId.Basic,
                RankId = RankId.Advanced,
                TotalKills = 200,
                MaxKillingSpree = 25,
                SkinId = 100
            },
            new("Basic_Player(6)", Password)
            {
                RoleId = RoleId.Basic,
                RankId = RankId.Hitman,
                TotalKills = 251,
                MaxKillingSpree = 50,
                SkinId = 98
            },
            new("Basic_Player(7)", Password)
            {
                RoleId = RoleId.Basic,
                RankId = RankId.Advanced,
                TotalKills = 200,
                MaxKillingSpree = 30,
                SkinId = 150
            }
        ];

        return players.ToDictionary(player => player.Id, player => player);
    }
}
