
namespace VBOS.Models;

public class PlayerScheduleAssignment
{
    public int Id { get; set; }
    public int PlayerId { get; set; }
    public Player? Player { get; set; }
    public int TrainingSlotId { get; set; }
    public TrainingSlot? TrainingSlot { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}
