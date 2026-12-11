namespace VBOS.Models;

public class SkillAssessment
{
    public int Id { get; set; }
    public int PlayerId { get; set; }
    public Player Player { get; set; } = null!;
    public int SkillId { get; set; }
    public Skill Skill { get; set; } = null!;
    public decimal Score { get; set; }
    public DateTime AssessmentDate { get; set; } = DateTime.Today;
    public string? Notes { get; set; }
}
