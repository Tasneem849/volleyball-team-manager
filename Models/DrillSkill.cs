namespace VBOS.Models;

public class DrillSkill
{
    public int Id { get; set; }
    public int DrillId { get; set; }
    public Drill? Drill { get; set; }
    public int SkillId { get; set; }
    public Skill? Skill { get; set; }
}
