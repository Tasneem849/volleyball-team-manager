using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace VBOS.Migrations
{
    /// <inheritdoc />
    public partial class AddTrainingAndDevelopmentSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Drills",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    Difficulty = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    RecommendedDurationMinutes = table.Column<int>(type: "INTEGER", nullable: false),
                    MinimumPlayers = table.Column<int>(type: "INTEGER", nullable: false),
                    MaximumPlayers = table.Column<int>(type: "INTEGER", nullable: true),
                    CourtArea = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    Equipment = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    Instructions = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                    CoachingPoints = table.Column<string>(type: "TEXT", maxLength: 3000, nullable: true),
                    Progressions = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true),
                    Regressions = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Drills", x => x.Id);
                    table.CheckConstraint("CK_Drill_ValidDuration", "\"RecommendedDurationMinutes\" > 0");
                    table.CheckConstraint("CK_Drill_ValidMaximumPlayers", "\"MaximumPlayers\" IS NULL OR \"MaximumPlayers\" >= \"MinimumPlayers\"");
                    table.CheckConstraint("CK_Drill_ValidMinimumPlayers", "\"MinimumPlayers\" > 0");
                });

            migrationBuilder.CreateTable(
                name: "Skills",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Category = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Skills", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TrainingSlots",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    DayOfWeek = table.Column<int>(type: "INTEGER", nullable: false),
                    StartTime = table.Column<TimeSpan>(type: "TEXT", nullable: false),
                    EndTime = table.Column<TimeSpan>(type: "TEXT", nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrainingSlots", x => x.Id);
                    table.CheckConstraint("CK_TrainingSlot_ValidTimes", "\"EndTime\" > \"StartTime\"");
                });

            migrationBuilder.CreateTable(
                name: "DrillSkills",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    DrillId = table.Column<int>(type: "INTEGER", nullable: false),
                    SkillId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DrillSkills", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DrillSkills_Drills_DrillId",
                        column: x => x.DrillId,
                        principalTable: "Drills",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DrillSkills_Skills_SkillId",
                        column: x => x.SkillId,
                        principalTable: "Skills",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SkillAssessments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PlayerId = table.Column<int>(type: "INTEGER", nullable: false),
                    SkillId = table.Column<int>(type: "INTEGER", nullable: false),
                    Score = table.Column<double>(type: "REAL", nullable: false),
                    AssessmentDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SkillAssessments", x => x.Id);
                    table.CheckConstraint("CK_SkillAssessments_Score_Range", "\"Score\" >= 1.0 AND \"Score\" <= 5.0");
                    table.ForeignKey(
                        name: "FK_SkillAssessments_Players_PlayerId",
                        column: x => x.PlayerId,
                        principalTable: "Players",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SkillAssessments_Skills_SkillId",
                        column: x => x.SkillId,
                        principalTable: "Skills",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PlayerScheduleAssignments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PlayerId = table.Column<int>(type: "INTEGER", nullable: false),
                    TrainingSlotId = table.Column<int>(type: "INTEGER", nullable: false),
                    StartDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    EndDate = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlayerScheduleAssignments", x => x.Id);
                    table.CheckConstraint("CK_PlayerScheduleAssignment_ValidDates", "\"EndDate\" IS NULL OR \"EndDate\" >= \"StartDate\"");
                    table.ForeignKey(
                        name: "FK_PlayerScheduleAssignments_Players_PlayerId",
                        column: x => x.PlayerId,
                        principalTable: "Players",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PlayerScheduleAssignments_TrainingSlots_TrainingSlotId",
                        column: x => x.TrainingSlotId,
                        principalTable: "TrainingSlots",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PracticeSessions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TrainingSlotId = table.Column<int>(type: "INTEGER", nullable: true),
                    StartDateTime = table.Column<DateTime>(type: "TEXT", nullable: false),
                    EndDateTime = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Status = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PracticeSessions", x => x.Id);
                    table.CheckConstraint("CK_PracticeSession_EndAfterStart", "\"EndDateTime\" > \"StartDateTime\"");
                    table.ForeignKey(
                        name: "FK_PracticeSessions_TrainingSlots_TrainingSlotId",
                        column: x => x.TrainingSlotId,
                        principalTable: "TrainingSlots",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AttendanceRecords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PlayerId = table.Column<int>(type: "INTEGER", nullable: false),
                    PracticeSessionId = table.Column<int>(type: "INTEGER", nullable: false),
                    Status = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    RecordedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AttendanceRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AttendanceRecords_Players_PlayerId",
                        column: x => x.PlayerId,
                        principalTable: "Players",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AttendanceRecords_PracticeSessions_PracticeSessionId",
                        column: x => x.PracticeSessionId,
                        principalTable: "PracticeSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PracticeDrills",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PracticeSessionId = table.Column<int>(type: "INTEGER", nullable: false),
                    DrillId = table.Column<int>(type: "INTEGER", nullable: false),
                    SequenceNumber = table.Column<int>(type: "INTEGER", nullable: false),
                    DrillNameSnapshot = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    DescriptionSnapshot = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    DifficultySnapshot = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    RecommendedDurationMinutesSnapshot = table.Column<int>(type: "INTEGER", nullable: false),
                    MinimumPlayersSnapshot = table.Column<int>(type: "INTEGER", nullable: false),
                    MaximumPlayersSnapshot = table.Column<int>(type: "INTEGER", nullable: true),
                    CourtAreaSnapshot = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    EquipmentSnapshot = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    InstructionsSnapshot = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                    CoachingPointsSnapshot = table.Column<string>(type: "TEXT", maxLength: 3000, nullable: true),
                    ProgressionsSnapshot = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true),
                    RegressionsSnapshot = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true),
                    ActualDurationMinutes = table.Column<int>(type: "INTEGER", nullable: true),
                    Status = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PracticeDrills", x => x.Id);
                    table.CheckConstraint("CK_PracticeDrill_ActualDuration", "\"ActualDurationMinutes\" IS NULL OR \"ActualDurationMinutes\" > 0");
                    table.CheckConstraint("CK_PracticeDrill_MaximumPlayers", "\"MaximumPlayersSnapshot\" IS NULL OR \"MaximumPlayersSnapshot\" >= \"MinimumPlayersSnapshot\"");
                    table.CheckConstraint("CK_PracticeDrill_MinimumPlayers", "\"MinimumPlayersSnapshot\" > 0");
                    table.CheckConstraint("CK_PracticeDrill_RecommendedDuration", "\"RecommendedDurationMinutesSnapshot\" > 0");
                    table.CheckConstraint("CK_PracticeDrill_Sequence", "\"SequenceNumber\" > 0");
                    table.ForeignKey(
                        name: "FK_PracticeDrills_Drills_DrillId",
                        column: x => x.DrillId,
                        principalTable: "Drills",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PracticeDrills_PracticeSessions_PracticeSessionId",
                        column: x => x.PracticeSessionId,
                        principalTable: "PracticeSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PlayerDrillParticipations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    AttendanceRecordId = table.Column<int>(type: "INTEGER", nullable: false),
                    PracticeDrillId = table.Column<int>(type: "INTEGER", nullable: false),
                    Status = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlayerDrillParticipations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlayerDrillParticipations_AttendanceRecords_AttendanceRecordId",
                        column: x => x.AttendanceRecordId,
                        principalTable: "AttendanceRecords",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PlayerDrillParticipations_PracticeDrills_PracticeDrillId",
                        column: x => x.PracticeDrillId,
                        principalTable: "PracticeDrills",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PracticeDrillSkills",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PracticeDrillId = table.Column<int>(type: "INTEGER", nullable: false),
                    SkillId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PracticeDrillSkills", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PracticeDrillSkills_PracticeDrills_PracticeDrillId",
                        column: x => x.PracticeDrillId,
                        principalTable: "PracticeDrills",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PracticeDrillSkills_Skills_SkillId",
                        column: x => x.SkillId,
                        principalTable: "Skills",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Skills",
                columns: new[] { "Id", "Category", "Description", "IsActive", "Name" },
                values: new object[,]
                {
                    { 1, "Technical", "Serve execution and consistency", true, "Serving" },
                    { 2, "Technical", null, true, "Passing" },
                    { 3, "Technical", null, true, "Setting" },
                    { 4, "Technical", null, true, "Attacking" },
                    { 5, "Technical", null, true, "Blocking" },
                    { 6, "Technical", null, true, "Digging" },
                    { 7, "Tactical", null, true, "Serve Receive" },
                    { 8, "Tactical", null, true, "Rotation" },
                    { 9, "Tactical", null, true, "Positioning" },
                    { 10, "Mental", null, true, "Communication" },
                    { 11, "Tactical", null, true, "Decision Making" },
                    { 12, "Tactical", null, true, "Game Understanding" },
                    { 13, "Physical", null, true, "Agility" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceRecords_PlayerId",
                table: "AttendanceRecords",
                column: "PlayerId");

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceRecords_PlayerId_PracticeSessionId",
                table: "AttendanceRecords",
                columns: new[] { "PlayerId", "PracticeSessionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceRecords_PracticeSessionId",
                table: "AttendanceRecords",
                column: "PracticeSessionId");

            migrationBuilder.CreateIndex(
                name: "IX_Drills_Name",
                table: "Drills",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_DrillSkills_DrillId_SkillId",
                table: "DrillSkills",
                columns: new[] { "DrillId", "SkillId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DrillSkills_SkillId",
                table: "DrillSkills",
                column: "SkillId");

            migrationBuilder.CreateIndex(
                name: "IX_PlayerDrillParticipations_AttendanceRecordId_PracticeDrillId",
                table: "PlayerDrillParticipations",
                columns: new[] { "AttendanceRecordId", "PracticeDrillId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PlayerDrillParticipations_PracticeDrillId",
                table: "PlayerDrillParticipations",
                column: "PracticeDrillId");

            migrationBuilder.CreateIndex(
                name: "IX_PlayerScheduleAssignments_PlayerId_TrainingSlotId_StartDate",
                table: "PlayerScheduleAssignments",
                columns: new[] { "PlayerId", "TrainingSlotId", "StartDate" });

            migrationBuilder.CreateIndex(
                name: "IX_PlayerScheduleAssignments_TrainingSlotId",
                table: "PlayerScheduleAssignments",
                column: "TrainingSlotId");

            migrationBuilder.CreateIndex(
                name: "IX_PracticeDrills_DrillId",
                table: "PracticeDrills",
                column: "DrillId");

            migrationBuilder.CreateIndex(
                name: "IX_PracticeDrills_PracticeSessionId_DrillId",
                table: "PracticeDrills",
                columns: new[] { "PracticeSessionId", "DrillId" });

            migrationBuilder.CreateIndex(
                name: "IX_PracticeDrills_PracticeSessionId_SequenceNumber",
                table: "PracticeDrills",
                columns: new[] { "PracticeSessionId", "SequenceNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PracticeDrillSkills_PracticeDrillId_SkillId",
                table: "PracticeDrillSkills",
                columns: new[] { "PracticeDrillId", "SkillId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PracticeDrillSkills_SkillId",
                table: "PracticeDrillSkills",
                column: "SkillId");

            migrationBuilder.CreateIndex(
                name: "IX_PracticeSessions_StartDateTime",
                table: "PracticeSessions",
                column: "StartDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_PracticeSessions_TrainingSlotId",
                table: "PracticeSessions",
                column: "TrainingSlotId");

            migrationBuilder.CreateIndex(
                name: "IX_SkillAssessments_PlayerId_SkillId_AssessmentDate",
                table: "SkillAssessments",
                columns: new[] { "PlayerId", "SkillId", "AssessmentDate" });

            migrationBuilder.CreateIndex(
                name: "IX_SkillAssessments_SkillId",
                table: "SkillAssessments",
                column: "SkillId");

            migrationBuilder.CreateIndex(
                name: "IX_Skills_Name",
                table: "Skills",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TrainingSlots_DayOfWeek_IsActive",
                table: "TrainingSlots",
                columns: new[] { "DayOfWeek", "IsActive" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DrillSkills");

            migrationBuilder.DropTable(
                name: "PlayerDrillParticipations");

            migrationBuilder.DropTable(
                name: "PlayerScheduleAssignments");

            migrationBuilder.DropTable(
                name: "PracticeDrillSkills");

            migrationBuilder.DropTable(
                name: "SkillAssessments");

            migrationBuilder.DropTable(
                name: "AttendanceRecords");

            migrationBuilder.DropTable(
                name: "PracticeDrills");

            migrationBuilder.DropTable(
                name: "Skills");

            migrationBuilder.DropTable(
                name: "Drills");

            migrationBuilder.DropTable(
                name: "PracticeSessions");

            migrationBuilder.DropTable(
                name: "TrainingSlots");
        }
    }
}
