namespace CTF.Application.Teams;

public class Team 
{
    public static readonly Team Alpha;
    public static readonly Team Beta;
    public static readonly Team None;

    private Team(
        TeamId id,
        SkinTeamId skinId,
        string name,
        string colorName,
        string gameTextColor,
        Color colorHex,
        TeamSounds sounds,
        Flag flag)
    {
        Id = id;
        SkinId = skinId;
        Name = name;
        ColorName = colorName;
        GameTextColor = gameTextColor;
        ColorHex = colorHex;
        Sounds = sounds;
        Flag = flag;
    }

    static Team()
    {
        Alpha = new Team(
            id: TeamId.Alpha,
            skinId: SkinTeamId.Alpha,
            name: "Alpha",
            colorName: "red",
            gameTextColor: "~r~",
            colorHex: new Color(255, 32, 64, 00),
            sounds: TeamSounds.Alpha,
            flag: new Flag
            {
                Model = FlagModel.Red,
                Icon = FlagIcon.Red,
                Name = "Red",
                ColorHex = Color.Red
            });

        Beta = new Team(
            id: TeamId.Beta,
            skinId: SkinTeamId.Beta,
            name: "Beta",
            colorName: "blue",
            gameTextColor: "~b~",
            colorHex: new Color(0, 136, 255, 00),
            sounds: TeamSounds.Beta,
            flag: new Flag
            {
                Model = FlagModel.Blue,
                Icon = FlagIcon.Blue,
                Name = "Blue",
                ColorHex = Color.Blue
            });

        Alpha.RivalTeam = Beta;
        Beta.RivalTeam = Alpha;

        None = new NoTeam(
            id: TeamId.NoTeam,
            skinId: SkinTeamId.NoTeam,
            name: "NoTeam",
            colorName: "white",
            gameTextColor: "~w~",
            colorHex: new Color(255, 255, 255, 00),
            sounds: TeamSounds.None,
            flag: new Flag
            {
                Model = FlagModel.None,
                Icon = FlagIcon.White,
                Name = "NoTeam",
                ColorHex = Color.White
            });

        None.RivalTeam = None;
    }

    public TeamId Id { get; }
    public SkinTeamId SkinId { get; }
    public string Name { get; }
    public string ColorName { get; }

    /// <summary>
    /// Gets the text color used by open.mp <c>GameText</c>.
    /// </summary>
    /// <remarks>
    /// See the <see href="https://open.mp/docs/scripting/resources/gametextstyles#text-colors">
    /// open.mp GameText text colors documentation
    /// </see>.
    /// </remarks>
    public string GameTextColor { get; }

    public Color ColorHex { get; }
    public TeamSounds Sounds { get; }
    public Flag Flag { get; }
    public Team RivalTeam { get; private set; } = null!;
    public TeamMembers Members { get; } = [];
    public TeamStatsPerRound StatsPerRound { get; } = new();
    public virtual string GetMembersAsText() => $"{Members.Count}";
    public virtual string GetScoreAsText() => $"{Name}: {StatsPerRound.Score}";
    public virtual bool IsFull() => Members.Count > RivalTeam.Members.Count;
    public virtual bool IsWinner() => StatsPerRound.Score > RivalTeam.StatsPerRound.Score;
    public virtual void Reset()
    {
        StatsPerRound.Reset();
        Members.Clear();
        Flag.Reset();
    }

    public virtual string GetAvailabilityMessage()
        => IsFull() ? 
        $"~y~{Name}~n~~r~ not available" : 
        $"~y~{Name}~n~~r~ available";

    /// <summary>
    /// Handles a player's interaction with the team's flag.
    /// </summary>
    /// <param name="flagPicker">
    /// The player interacting with the team's flag.
    /// </param>
    /// <returns>
    /// The status resulting from the interaction.
    /// </returns>
    public virtual FlagStatus HandleFlagInteraction(Player flagPicker)
    {
        ArgumentNullException.ThrowIfNull(flagPicker);
        if (Flag.Status == FlagStatus.BasePosition)
        {
            if (flagPicker.Team == (int)RivalTeam.Id)
            {
                Flag.Capture(flagPicker);
                return FlagStatus.Captured;
            }

            if (flagPicker == RivalTeam.Flag.Carrier)
            {
                RivalTeam.Flag.ReturnToBase();
                StatsPerRound.AddScore();
                return FlagStatus.Brought;
            }

            return FlagStatus.BasePosition;
        }

        if (flagPicker.Team == (int)Id)
        {
            Flag.ReturnToBase();
            return FlagStatus.Returned;
        }

        Flag.Take(flagPicker);
        return FlagStatus.Taken;
    }

    private class NoTeam(
        TeamId id,
        SkinTeamId skinId,
        string name,
        string colorName,
        string gameTextColor,
        Color colorHex,
        TeamSounds sounds,
        Flag flag) : Team(id, skinId, name, colorName, gameTextColor, colorHex, sounds, flag)
    {
        public override string GetAvailabilityMessage() => string.Empty;
        public override FlagStatus HandleFlagInteraction(Player flagPicker) => FlagStatus.BasePosition;
        public override string GetMembersAsText() => string.Empty;
        public override string GetScoreAsText() => string.Empty;
        public override bool IsFull() => false;
        public override bool IsWinner() => false;
        public override void Reset()
        {
            StatsPerRound.Reset();
            Members.Clear();
            Flag.Reset();
        }
    }
}
