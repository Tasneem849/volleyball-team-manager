using Microsoft.EntityFrameworkCore;
using VBOS.Models;
using VBOS.Enums;

namespace VBOS.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}
    public DbSet<Player> Players => Set<Player>();
    public DbSet<TrainingSlot> TrainingSlots => Set<TrainingSlot>();
    public DbSet<PracticeSession> PracticeSessions => Set<PracticeSession>();
    public DbSet<PlayerScheduleAssignment> PlayerScheduleAssignments => Set<PlayerScheduleAssignment>();
    public DbSet<Skill> Skills => Set<Skill>();
    public DbSet<Drill> Drills => Set<Drill>();
    public DbSet<DrillSkill> DrillSkills => Set<DrillSkill>();
    public DbSet<PracticeDrill> PracticeDrills => Set<PracticeDrill>();
    public DbSet<PracticeDrillSkill> PracticeDrillSkills => Set<PracticeDrillSkill>();
    public DbSet<AttendanceRecord> AttendanceRecords => Set<AttendanceRecord>();
    public DbSet<PlayerDrillParticipation> PlayerDrillParticipations => Set<PlayerDrillParticipation>();
    public DbSet<SkillAssessment> SkillAssessments => Set<SkillAssessment>();
    public DbSet<PlayerScheduleException> PlayerScheduleExceptions => Set<PlayerScheduleException>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Player>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.FullName).IsRequired().HasMaxLength(100);
            entity.Property(p => p.NickName).HasMaxLength(50);
            entity.Property(p => p.Position).HasMaxLength(30);
            entity.Property(p => p.JerseyNumber).HasMaxLength(5);
        });

        modelBuilder.Entity<TrainingSlot>(entity =>
{
    entity.HasKey(s => s.Id);

    entity.Property(s => s.DayOfWeek)
        .HasConversion<int>();

    entity.HasIndex(s => new
    {
        s.DayOfWeek,
        s.IsActive
    });

    entity.ToTable(table =>
        table.HasCheckConstraint(
            "CK_TrainingSlot_ValidTimes",
            "\"EndTime\" > \"StartTime\""
        )
    );
});

        modelBuilder.Entity<PlayerScheduleAssignment>(entity =>
        {
            entity.HasKey(a => a.Id);

            entity.HasOne(a => a.Player)
                .WithMany(p => p.ScheduleAssignments)
                .HasForeignKey(a => a.PlayerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(a => a.TrainingSlot)
                .WithMany(s => s.PlayerAssignments)
                .HasForeignKey(a => a.TrainingSlotId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(a => new
            {
                a.PlayerId,
                a.TrainingSlotId,
                a.StartDate
            });

            entity.ToTable(table =>
                table.HasCheckConstraint(
                    "CK_PlayerScheduleAssignment_ValidDates",
                    "\"EndDate\" IS NULL OR \"EndDate\" >= \"StartDate\""
                )
            );
        });

        modelBuilder.Entity<PracticeSession>(entity =>
        {
            entity.HasKey(p => p.Id);

            entity.HasOne(p => p.TrainingSlot)
                .WithMany(s => s.PracticeSessions)
                .HasForeignKey(p => p.TrainingSlotId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.Property(p => p.Status)
                .HasConversion<string>()
                .HasMaxLength(20);

            entity.Property(p => p.Notes)
                .HasMaxLength(1000);

            entity.ToTable(table =>
                table.HasCheckConstraint(
                    "CK_PracticeSession_EndAfterStart",
                    "\"EndDateTime\" > \"StartDateTime\""
                )
            );

            entity.HasIndex(p => p.StartDateTime);
        });
            
        modelBuilder.Entity<Skill>(entity =>
        {
            entity.HasKey(s => s.Id);
            entity.Property(s => s.Name).IsRequired().HasMaxLength(100);
            entity.Property(s => s.Category).HasConversion<string>().HasMaxLength(30);
            entity.Property(s => s.Description).HasMaxLength(500);
            entity.HasIndex(s => s.Name).IsUnique();
            entity.HasData(
                new Skill
                {
                    Id = 1,
                    Name = "Serving",
                    Category = SkillCategory.Technical,
                    Description = "Serve execution and consistency"
                },
                new Skill
                {
                    Id = 2,
                    Name = "Passing",
                    Category = SkillCategory.Technical
                },
                new Skill
                {
                    Id = 3,
                    Name = "Setting",
                    Category = SkillCategory.Technical
                },
                new Skill
                {
                    Id = 4,
                    Name = "Attacking",
                    Category = SkillCategory.Technical
                },
                new Skill
                {
                    Id = 5,
                    Name = "Blocking",
                    Category = SkillCategory.Technical
                },
                new Skill
                {
                    Id = 6,
                    Name = "Digging",
                    Category = SkillCategory.Technical
                },
                new Skill
                {
                    Id = 7,
                    Name = "Serve Receive",
                    Category = SkillCategory.Tactical
                },
                new Skill
                {
                    Id = 8,
                    Name = "Rotation",
                    Category = SkillCategory.Tactical
                },
                new Skill
                {
                    Id = 9,
                    Name = "Positioning",
                    Category = SkillCategory.Tactical
                },
                new Skill
                {
                    Id = 10,
                    Name = "Communication",
                    Category = SkillCategory.Mental
                },
                new Skill
                {
                    Id = 11,
                    Name = "Decision Making",
                    Category = SkillCategory.Tactical
                },
                new Skill
                {
                    Id = 12,
                    Name = "Game Understanding",
                    Category = SkillCategory.Tactical
                },
                new Skill
                {
                    Id = 13,
                    Name = "Agility",
                    Category = SkillCategory.Physical
                }
            );
        });
    
        modelBuilder.Entity<Drill>(entity =>
        {
            entity.HasKey(d => d.Id);
            entity.Property(d => d.Name).IsRequired().HasMaxLength(150);
            entity.Property(d => d.Description).HasMaxLength(1000);
            entity.Property(d => d.Difficulty).HasConversion<string>().HasMaxLength(30);
            entity.Property(d => d.CourtArea).HasMaxLength(100);
            entity.Property(d => d.Equipment).HasMaxLength(1000);
            entity.Property(d => d.Instructions).HasMaxLength(4000);
            entity.Property(d => d.CoachingPoints).HasMaxLength(3000);
            entity.Property(d => d.Progressions).HasMaxLength(2000);
            entity.Property(d => d.Regressions).HasMaxLength(2000);
            entity.Property(d => d.Notes).HasMaxLength(2000);
            entity.HasIndex(d => d.Name);
            entity.ToTable(table =>
            {
                table.HasCheckConstraint(
                    "CK_Drill_ValidDuration",
                    "\"RecommendedDurationMinutes\" > 0");

                table.HasCheckConstraint(
                    "CK_Drill_ValidMinimumPlayers",
                    "\"MinimumPlayers\" > 0");

                table.HasCheckConstraint(
                    "CK_Drill_ValidMaximumPlayers",
                    "\"MaximumPlayers\" IS NULL OR \"MaximumPlayers\" >= \"MinimumPlayers\"");
            });
        });

        modelBuilder.Entity<DrillSkill>(entity =>
        {
            entity.HasKey(ds => ds.Id);
            entity.HasOne(ds => ds.Drill).WithMany(d => d.DrillSkills).HasForeignKey(ds => ds.DrillId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(ds => ds.Skill).WithMany(s => s.DrillSkills).HasForeignKey(ds => ds.SkillId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(ds => new { ds.DrillId, ds.SkillId }).IsUnique();
        });
    
        modelBuilder.Entity<PracticeDrill>(entity =>
        {
            entity.HasKey(pd => pd.Id);

            // Link to the actual practice.
            entity.HasOne(pd => pd.PracticeSession)
                .WithMany(p => p.PracticeDrills)
                .HasForeignKey(pd => pd.PracticeSessionId)
                .OnDelete(DeleteBehavior.Restrict);

            // Link to the reusable library drill.
            entity.HasOne(pd => pd.Drill)
                .WithMany(d => d.PracticeOccurrences)
                .HasForeignKey(pd => pd.DrillId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.Property(pd => pd.DrillNameSnapshot)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(pd => pd.DescriptionSnapshot)
                .HasMaxLength(1000);

            entity.Property(pd => pd.DifficultySnapshot)
                .HasConversion<string>()
                .HasMaxLength(30);

            entity.Property(pd => pd.CourtAreaSnapshot)
                .HasMaxLength(100);

            entity.Property(pd => pd.EquipmentSnapshot)
                .HasMaxLength(1000);

            entity.Property(pd => pd.InstructionsSnapshot)
                .HasMaxLength(4000);

            entity.Property(pd => pd.CoachingPointsSnapshot)
                .HasMaxLength(3000);

            entity.Property(pd => pd.ProgressionsSnapshot)
                .HasMaxLength(2000);

            entity.Property(pd => pd.RegressionsSnapshot)
                .HasMaxLength(2000);

            entity.Property(pd => pd.Notes)
                .HasMaxLength(2000);

            entity.Property(pd => pd.Status)
                .HasConversion<string>()
                .HasMaxLength(20);

            // Unique order number within each practice.
            entity.HasIndex(pd => new
            {
                pd.PracticeSessionId,
                pd.SequenceNumber
            }).IsUnique();

            entity.HasIndex(pd => new
            {
                pd.PracticeSessionId,
                pd.DrillId
            });

            entity.ToTable(table =>
            {
                table.HasCheckConstraint(
                    "CK_PracticeDrill_Sequence",
                    "\"SequenceNumber\" > 0");

                table.HasCheckConstraint(
                    "CK_PracticeDrill_RecommendedDuration",
                    "\"RecommendedDurationMinutesSnapshot\" > 0");

                table.HasCheckConstraint(
                    "CK_PracticeDrill_MinimumPlayers",
                    "\"MinimumPlayersSnapshot\" > 0");

                table.HasCheckConstraint(
                    "CK_PracticeDrill_MaximumPlayers",
                    "\"MaximumPlayersSnapshot\" IS NULL OR \"MaximumPlayersSnapshot\" >= \"MinimumPlayersSnapshot\"");

                table.HasCheckConstraint(
                    "CK_PracticeDrill_ActualDuration",
                    "\"ActualDurationMinutes\" IS NULL OR \"ActualDurationMinutes\" > 0");
            });
        });

        modelBuilder.Entity<PracticeDrillSkill>(entity =>
        {
            entity.HasKey(pds => pds.Id);

            entity.HasOne(pds => pds.PracticeDrill)
                .WithMany(pd => pd.PracticeDrillSkills)
                .HasForeignKey(pds => pds.PracticeDrillId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(pds => pds.Skill)
                .WithMany(s => s.PracticeDrillSkills)
                .HasForeignKey(pds => pds.SkillId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(pds => new
            {
                pds.PracticeDrillId,
                pds.SkillId
            }).IsUnique();
        });
    
        modelBuilder.Entity<AttendanceRecord>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.HasOne(a => a.Player)
                .WithMany(p => p.AttendanceRecords)
                .HasForeignKey(a => a.PlayerId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(a => a.PracticeSession)
                .WithMany(p => p.AttendanceRecords)
                .HasForeignKey(a => a.PracticeSessionId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.Property(a => a.Status).HasConversion<string>().HasMaxLength(20);
            entity.Property(a => a.Notes).HasMaxLength(1000);
            entity.HasIndex(a => new { a.PlayerId, a.PracticeSessionId }).IsUnique();
            entity.HasIndex(a => a.PlayerId);
        });
    
        modelBuilder.Entity<PlayerDrillParticipation>(entity =>
        {
            entity.HasKey(p => p.Id);

            entity.HasOne(p => p.AttendanceRecord)
                .WithMany(a => a.DrillParticipations)
                .HasForeignKey(p => p.AttendanceRecordId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(p => p.PracticeDrill)
                .WithMany(d => d.PlayerParticipations)
                .HasForeignKey(p => p.PracticeDrillId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.Property(p => p.Status)
                .HasConversion<string>()
                .HasMaxLength(20);

            entity.Property(p => p.Notes)
                .HasMaxLength(1000);

            entity.HasIndex(p => new
            {
                p.AttendanceRecordId,
                p.PracticeDrillId
            }).IsUnique();
        });
    
        modelBuilder.Entity<SkillAssessment>(entity =>
        {
            entity.HasKey(a => a.Id);

            entity.Property(a => a.Score)
                .HasConversion<double>();

            entity.Property(a => a.AssessmentDate)
                .IsRequired();

            entity.Property(a => a.Notes)
                .HasMaxLength(1000);

            entity.HasOne(a => a.Player)
                .WithMany(p => p.SkillAssessments)
                .HasForeignKey(a => a.PlayerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(a => a.Skill)
                .WithMany(s => s.Assessments)
                .HasForeignKey(a => a.SkillId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.ToTable(table =>
                table.HasCheckConstraint(
                    "CK_SkillAssessments_Score_Range",
                    "\"Score\" >= 1.0 AND \"Score\" <= 5.0"));

            entity.HasIndex(a => new
            {
                a.PlayerId,
                a.SkillId,
                a.AssessmentDate
            });
        });
    
        modelBuilder.Entity<PlayerScheduleException>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Notes).HasMaxLength(1000);
            entity.HasOne(e => e.Player).WithMany(p => p.ScheduleExceptions).HasForeignKey(e => e.PlayerId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.OriginalPracticeSession).WithMany(p => p.OriginalScheduleExceptions).HasForeignKey(e => e.OriginalPracticeSessionId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.ReplacementPracticeSession).WithMany(p => p.ReplacementScheduleExceptions).HasForeignKey(e => e.ReplacementPracticeSessionId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.PlayerId, e.OriginalPracticeSessionId }).IsUnique();
            entity.HasIndex(e => new { e.PlayerId, e.ReplacementPracticeSessionId }).IsUnique();
            entity.ToTable(table => table.HasCheckConstraint( "CK_PlayerScheduleException_DifferentSessions",
                                                              "\"OriginalPracticeSessionId\" <> \"ReplacementPracticeSessionId\""));
        });
    }
}
