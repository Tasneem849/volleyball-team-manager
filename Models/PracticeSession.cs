using VBOS.Enums;

namespace VBOS.Models;

public class PracticeSession
{
    public int Id { get; set; }
    public int? TrainingSlotId { get; set; }
    public TrainingSlot? TrainingSlot { get; set; }
    public DateTime StartDateTime { get; set; }
    public DateTime EndDateTime { get; set; }
    public PracticeStatus Status { get; set; } = PracticeStatus.Scheduled;
    public string? Notes { get; set; }
    public ICollection<PracticeDrill> PracticeDrills { get; set; } = new List<PracticeDrill>();
    public ICollection<AttendanceRecord> AttendanceRecords { get; set; } = new List<AttendanceRecord>();
    public ICollection<PlayerScheduleException> OriginalScheduleExceptions { get; set; } = new List<PlayerScheduleException>();
    public ICollection<PlayerScheduleException> ReplacementScheduleExceptions { get; set; } = new List<PlayerScheduleException>();
}
