using VBOS.Enums;

namespace VBOS.Models;

public class PlayerDrillParticipation
{
    public int Id { get; set; }
    public int AttendanceRecordId { get; set; }
    public AttendanceRecord? AttendanceRecord { get; set; }
    public int PracticeDrillId { get; set; }
    public PracticeDrill? PracticeDrill { get; set; }
    public DrillParticipationStatus Status { get; set; } = DrillParticipationStatus.Pending;
    public string? Notes { get; set; }
}
