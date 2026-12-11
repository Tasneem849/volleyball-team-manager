using Microsoft.EntityFrameworkCore;
using VBOS.Data;
using VBOS.Models;

namespace VBOS.Services;

public class TrainingSlotService
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory = new AppDbContextFactory();

    public async Task<List<TrainingSlot>> GetAllAsync (bool activeOnly = false)
    {
        await using var db = _contextFactory.CreateDbContext();

        var query = db.TrainingSlots.AsNoTracking();

        if (activeOnly)
        {
            query = query.Where(s => s.IsActive);
        }

        return await query.OrderBy(s => s.DayOfWeek)
                          .ThenBy(s => s.StartTime)
                          .ToListAsync();
    }

    public async Task<TrainingSlot> AddAsync (TrainingSlot slot)
    {
        ArgumentNullException.ThrowIfNull(slot);
        ValidateSlot(slot);
        await using var db = _contextFactory.CreateDbContext();

        if (slot.IsActive && await HasTimeConflictAsync(db, slot))
        {
            throw new InvalidOperationException("Another active training slot overlaps with this time.");
        }

        db.TrainingSlots.Add(slot);
        await db.SaveChangesAsync();
        return slot;
    }

    public async Task<bool> UpdateAsync (TrainingSlot slot)
    {
        ArgumentNullException.ThrowIfNull(slot);

        if (slot.Id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(slot.Id));
        }

        ValidateSlot(slot);
        
        await using var db = _contextFactory.CreateDbContext();

        var existingSlot = await db.TrainingSlots.FirstOrDefaultAsync(s => s.Id == slot.Id);

        if (existingSlot == null)
            return false;

        if (slot.IsActive && await HasTimeConflictAsync(db, slot, slot.Id))
        {
            throw new InvalidOperationException("Another active training slot overlaps with this time.");
        }

        existingSlot.DayOfWeek = slot.DayOfWeek;
        existingSlot.StartTime = slot.StartTime;
        existingSlot.EndTime = slot.EndTime;
        existingSlot.IsActive = slot.IsActive;

        await db.SaveChangesAsync();

        return true;
    }

    private static void ValidateSlot (TrainingSlot slot)
    {
        if (!Enum.IsDefined(typeof(DayOfWeek), slot.DayOfWeek))
        {
            throw new ArgumentException("Invalid day of the week.");
        }

        if (slot.StartTime < TimeSpan.Zero || slot.StartTime >= TimeSpan.FromDays(1))
        {
            throw new ArgumentException("Invalid start time.");
        }

        if (slot.EndTime <= slot.StartTime || slot.EndTime >= TimeSpan.FromDays(1))
        {
            throw new ArgumentException("End time must be later than start time and within the same day.");
        }
    }

    private static async Task<bool> HasTimeConflictAsync (AppDbContext db, TrainingSlot slot, int? excludedSlotId = null)
    {
        var query = db.TrainingSlots.Where(s =>
            s.DayOfWeek == slot.DayOfWeek &&
            s.IsActive &&
            slot.StartTime < s.EndTime &&
            slot.EndTime > s.StartTime);

        if (excludedSlotId.HasValue)
        {
            query = query.Where(s => s.Id != excludedSlotId.Value);
        }

        return await query.AnyAsync();
    }
}
