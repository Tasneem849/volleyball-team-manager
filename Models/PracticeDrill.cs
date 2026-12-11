using VBOS.Enums;

namespace VBOS.Models;

public class PracticeDrill
{
    public int Id { get; set; }
    public int PracticeSessionId { get; set; }
    public PracticeSession? PracticeSession { get; set; }
    public int DrillId { get; set; }
    public Drill? Drill { get; set; }
    public int SequenceNumber { get; set; }
    public string DrillNameSnapshot { get; set; } = string.Empty;
    public string? DescriptionSnapshot { get; set; }
    public DrillDifficulty DifficultySnapshot { get; set; }
    public int RecommendedDurationMinutesSnapshot { get; set; }
    public int MinimumPlayersSnapshot { get; set; }
    public int? MaximumPlayersSnapshot { get; set; }
    public string? CourtAreaSnapshot { get; set; }
    public string? EquipmentSnapshot { get; set; }
    public string? InstructionsSnapshot { get; set; }
    public string? CoachingPointsSnapshot { get; set; }
    public string? ProgressionsSnapshot { get; set; }
    public string? RegressionsSnapshot { get; set; }
    public int? ActualDurationMinutes { get; set; }
    public PracticeDrillStatus Status { get; set; } = PracticeDrillStatus.Planned;
    public string? Notes { get; set; }
    public ICollection<PracticeDrillSkill> PracticeDrillSkills { get; set; } = new List<PracticeDrillSkill>();
    public ICollection<PlayerDrillParticipation> PlayerParticipations { get; set; } = new List<PlayerDrillParticipation>();
}
