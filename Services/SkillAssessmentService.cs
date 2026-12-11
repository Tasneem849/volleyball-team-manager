using Microsoft.EntityFrameworkCore;
using VBOS.Data;
using VBOS.Enums;
using VBOS.Models;

namespace VBOS.Services;

public class SkillAssessmentService
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory = new AppDbContextFactory();

    public async Task<List<SkillAssessment>> GetByPlayerAsync (int playerId)
    {
        if (playerId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(playerId));
        }

        await using var db = _contextFactory.CreateDbContext();

        return await db.SkillAssessments
            .AsNoTracking()
            .Include(a => a.Skill)
            .Where(a => a.PlayerId == playerId)
            .OrderByDescending(a => a.AssessmentDate)
            .ThenBy(a => a.Skill.Name)
            .ThenByDescending(a => a.Id)
            .ToListAsync();
    }

    public async Task<SkillAssessment> AddAsync (SkillAssessment assessment)
    {
        ArgumentNullException.ThrowIfNull(assessment);

        if (assessment.PlayerId <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(assessment.PlayerId));
        }

        if (assessment.SkillId <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(assessment.SkillId));
        }

        if (assessment.Score < 1m || assessment.Score > 5m)
        {
            throw new ArgumentOutOfRangeException(
                nameof(assessment.Score),
                "Assessment score must be between 1 and 5.");
        }

        await using var db = _contextFactory.CreateDbContext();

        db.SkillAssessments.Add(assessment);

        await db.SaveChangesAsync();

        return assessment;
    }

    public async Task<PlayerLevel?> GetCurrentLevelAsync (int playerId)
    {
        var assessments = await GetByPlayerAsync(playerId);
        return PlayerLevelCalculator.Calculate(assessments);
    }
}
