using VBOS.Enums;

namespace VBOS.Models;

public class Drill
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DrillDifficulty Difficulty { get; set; } = DrillDifficulty.Intermediate;
    public int RecommendedDurationMinutes { get; set; } = 10;
    public int MinimumPlayers { get; set; } = 2;
    public int? MaximumPlayers { get; set; }
    public string? CourtArea { get; set; }
    public string? Equipment { get; set; }
    public string? Instructions { get; set; }
    public string? CoachingPoints { get; set; }
    public string? Progressions { get; set; }
    public string? Regressions { get; set; }
    public string? Notes { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<DrillSkill> DrillSkills { get; set; } = new List<DrillSkill>();
    public ICollection<PracticeDrill> PracticeOccurrences { get; set; } = new List<PracticeDrill>();
}
