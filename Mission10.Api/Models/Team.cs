namespace Mission10.Api.Models;

public class Team
{
    public int TeamId { get; set; }
    public string TeamName { get; set; } = string.Empty;
    public int? CaptainId { get; set; }
    public ICollection<Bowler> Bowlers { get; set; } = [];
}
