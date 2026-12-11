namespace VBOS.Models;

public class PlayerScheduleException
{
    public int Id { get; set; }

    public int PlayerId { get; set; }
    public Player? Player { get; set; }
    
    public int OriginalPracticeSessionId { get; set; }
    public PracticeSession? OriginalPracticeSession { get; set; }

    public int ReplacementPracticeSessionId { get; set; }
    public PracticeSession? ReplacementPracticeSession { get; set; }

    public string? Notes { get; set; }
}