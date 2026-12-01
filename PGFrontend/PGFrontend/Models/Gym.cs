namespace PGFrontend.Models
{
    /// <summary>A gym as returned by GET /api/gyms.</summary>
    public sealed record Gym(int Id, string Name);
}
