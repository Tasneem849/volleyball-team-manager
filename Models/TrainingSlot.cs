namespace VBOS.Models;

public class TrainingSlot
{
    public int Id { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<PlayerScheduleAssignment> PlayerAssignments { get; set; } = new List<PlayerScheduleAssignment>();
    public ICollection<PracticeSession> PracticeSessions { get; set; } = new List<PracticeSession>();
}
