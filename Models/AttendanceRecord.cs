using VBOS.Enums;

namespace VBOS.Models;

public class AttendanceRecord
{
    public int Id { get; set; }
    public int PlayerId { get; set; }
    public Player? Player { get; set; }
    public int PracticeSessionId { get; set; }
    public PracticeSession? PracticeSession { get; set; }
    public AttendanceStatus Status { get; set; } = AttendanceStatus.Pending;
    public string? Notes { get; set; }
    public DateTime? RecordedAt { get; set; }
    public ICollection<PlayerDrillParticipation> DrillParticipations { get; set; } = new List<PlayerDrillParticipation>();
}
