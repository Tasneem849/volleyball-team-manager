using Microsoft.EntityFrameworkCore;
using VBOS.Data;
using VBOS.Models;

namespace VBOS.Services;

public class PlayerService
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory = new AppDbContextFactory();

    public async Task<List<Player>> GetAllAsync()
    {
        await using var db = _contextFactory.CreateDbContext();
        return await db.Players.AsNoTracking().OrderBy(p => p.FullName).ToListAsync();
    }

    public async Task<Player> AddAsync(Player player)
    {
        await using var db = _contextFactory.CreateDbContext();
        db.Players.Add(player);
        await db.SaveChangesAsync();
        return player;
    }

    public async Task<bool> UpdateAsync(Player player)
    {
        await using var db = _contextFactory.CreateDbContext();
        Player? existingPlayer = await db.Players.FindAsync(player.Id);
        if (existingPlayer == null)
            return false;

        existingPlayer.FullName = player.FullName;
        existingPlayer.NickName = player.NickName;
        existingPlayer.Position = player.Position;
        existingPlayer.JerseyNumber = player.JerseyNumber;
        existingPlayer.BirthDate = player.BirthDate;
        existingPlayer.JoinDate = player.JoinDate;
        existingPlayer.IsActive = player.IsActive;
        
        await db.SaveChangesAsync();
        return true;
    }
}
