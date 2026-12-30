namespace CTF.Application.Players.TopPlayers;

public class TopPlayersByTotalKills
{
    public required string PlayerName { get; init; }
    public required int TotalKills { get; init; }
    public required RankId Rank { get; init; }
}
