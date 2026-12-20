namespace Portal.GMod.Tests.Entities;

public sealed class TeamTests
{
    private const string Setup =
        """
        team.SetUp(1, "Red", Color(255, 0, 0))
        team.SetUp(2, "Blue", Color(0, 0, 255))
        team.SetUp(3, "Secret", Color(0, 0, 0), false)
        local a, b = player.CreateNextBot("A"), player.CreateNextBot("B")

        """;

    [Theory]
    [InlineData("team.GetName(TEAM_SPECTATOR), team.GetName(TEAM_CONNECTING)", "Spectator Joining/Connecting")]
    [InlineData("team.Joinable(TEAM_SPECTATOR), team.Joinable(TEAM_UNASSIGNED), team.Joinable(5)", "true false false")]
    [InlineData("team.GetName(5) == '', team.Valid(5), team.GetColor(5)", "true false 255 255 100 255")]
    [InlineData("team.SetColor(5, Color(1, 1, 1)), team.GetClass(5), (team.GetSpawnPoints(5))", "false nil nil")]
    [InlineData("team.BestAutoJoinTeam(), team.GetScore(1)", "1001 0")]
    public void Predefined_and_unknown_teams(string expression, string expected)
    {
        Assert.Equal(expected, GModFixture.Evaluate(expression));
    }

    [Fact]
    public void Members_and_scores()
    {
        var output = GModFixture.Output(Setup +
            """
            a:SetTeam(1) b:SetTeam(1)
            a:SetFrags(2) b:SetFrags(3) b:SetDeaths(1)
            print(team.NumPlayers(1), team.GetPlayers(1)[2] == b, team.TotalFrags(1), team.TotalDeaths(1))
            team.SetScore(1, 5) team.AddScore(1, 2)
            print(team.GetScore(1), team.GetScore(2), team.GetAllTeams()[2].Name, team.Joinable(3))
            """);

        Assert.Equal(["2\ttrue\t5\t1", "7\t0\tBlue\tfalse"], output);
    }

    [Fact]
    public void Players_join_the_smallest_team()
    {
        var output = GModFixture.Output(Setup +
            """
            print(team.BestAutoJoinTeam())
            a:SetTeam(1)
            print(team.BestAutoJoinTeam())
            """);

        Assert.Equal(["1", "2"], output);
    }

    [Fact]
    public void Spawn_points_and_classes()
    {
        var output = GModFixture.Output(Setup +
            """
            team.SetSpawnPoint(1, "info_red") team.SetClass(1, { "soldier" })
            print(#team.GetSpawnPoints(1), team.GetSpawnPoint(1)[1], team.GetClass(1)[1])
            ents.Create("info_red")
            print(team.GetSpawnPoints(1)[1])
            """);

        Assert.Equal(["0\tinfo_red\tsoldier", "Entity [17][info_red]"], output);
    }
}
