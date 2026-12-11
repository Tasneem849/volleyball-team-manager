namespace VBOS.Models;

public class PracticeDrillSkill
{
    public int Id { get; set; }
    public int PracticeDrillId { get; set; }
    public PracticeDrill? PracticeDrill { get; set; }
    public int SkillId { get; set; }
    public Skill? Skill { get; set; }
}
