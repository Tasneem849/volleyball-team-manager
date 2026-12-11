using Microsoft.EntityFrameworkCore;
using VBOS.Data;
using VBOS.Enums;
using VBOS.Models;

namespace VBOS.Services;

public class PlayerScheduleExceptionService
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory = new AppDbContextFactory();
}
