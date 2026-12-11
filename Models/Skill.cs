using VBOS.Enums;

namespace VBOS.Models;

public class Skill
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public SkillCategory Category { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<DrillSkill> DrillSkills { get; set; } = new List<DrillSkill>();
    public ICollection<PracticeDrillSkill> PracticeDrillSkills { get; set; } = new List<PracticeDrillSkill>();
    public ICollection<SkillAssessment> Assessments { get; set; } = new List<SkillAssessment>();
}
