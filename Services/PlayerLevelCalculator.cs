using VBOS.Enums;
using VBOS.Models;

namespace VBOS.Services;

public static class PlayerLevelCalculator
{
    public const int DefaultMinimumAssessedSkills = 3;

    public static PlayerLevel? Calculate(
        IEnumerable<SkillAssessment> assessments,
        int minimumAssessedSkills = DefaultMinimumAssessedSkills)
    {
        ArgumentNullException.ThrowIfNull(assessments);
        ArgumentOutOfRangeException.ThrowIfLessThan(minimumAssessedSkills, 1);

        var latestAssessments = assessments.GroupBy(a => a.SkillId)
                                           .Select(group => group.OrderByDescending(a => a.AssessmentDate)
                                                                 .ThenByDescending(a => a.Id).First())
                                           .ToList();
        
        if (latestAssessments.Count < minimumAssessedSkills)
            return null;
        
        decimal averageScore = latestAssessments.Average(a => a.Score);

        if (averageScore < 2.5m)
            return PlayerLevel.Beginner;

        if (averageScore < 4.0m)
            return PlayerLevel.Intermediate;

        return PlayerLevel.Advanced;
    }   
}
