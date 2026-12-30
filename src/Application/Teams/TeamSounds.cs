namespace CTF.Application.Teams;

public class TeamSounds
{
    private readonly string _flagDropped;
    private readonly string _flagReturned;
    private readonly string _flagTaken;
    private readonly string _teamScores;

    public static readonly TeamSounds None;
    public static readonly TeamSounds Alpha;
    public static readonly TeamSounds Beta;

    static TeamSounds()
    {
        var reader = new EnvReader();
        var defaultValue = string.Empty;

        Alpha = new(
            flagDropped: reader.EnvString("RedFlagDroppedUrl", defaultValue),
            flagReturned: reader.EnvString("RedFlagReturnedUrl", defaultValue),
            flagTaken: reader.EnvString("RedFlagTakenUrl", defaultValue),
            teamScores: reader.EnvString("RedTeamScoresUrl", defaultValue)
        );

        Beta = new(
            flagDropped: reader.EnvString("BlueFlagDroppedUrl", defaultValue),
            flagReturned: reader.EnvString("BlueFlagReturnedUrl", defaultValue),
            flagTaken: reader.EnvString("BlueFlagTakenUrl", defaultValue),
            teamScores: reader.EnvString("BlueTeamScoresUrl", defaultValue)
        );

        None = new(
            flagDropped: defaultValue,
            flagReturned: defaultValue,
            flagTaken: defaultValue,
            teamScores: defaultValue
        );
    }

    private TeamSounds(
        string flagDropped,
        string flagReturned,
        string flagTaken,
        string teamScores)
    {
        _flagDropped = flagDropped;
        _flagReturned = flagReturned;
        _flagTaken = flagTaken;
        _teamScores = teamScores;
    }

    /// <summary>
    /// Plays the sound when the team's flag is taken.
    /// </summary>
    public void PlayFlagTakenSound()
        => PlayAudioStreamToAll(_flagTaken);

    /// <summary>
    /// Plays the sound when the team's flag is dropped.
    /// </summary>
    public void PlayFlagDroppedSound()
        => PlayAudioStreamToAll(_flagDropped);

    /// <summary>
    /// Plays the sound when the team's flag is returned.
    /// </summary>
    public void PlayFlagReturnedSound()
        => PlayAudioStreamToAll(_flagReturned);

    /// <summary>
    /// Plays the sound when the team scores.
    /// </summary>
    public void PlayTeamScoresSound()
        => PlayAudioStreamToAll(_teamScores);

    private static void PlayAudioStreamToAll(string url)
    {
        IEnumerable<Player> players = MatchPlayers.GetAll();
        foreach (Player player in players)
            player.PlayAudioStream(url);
    }
}
