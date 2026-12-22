using System;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Invokable.Storages.Migrations;

/// <summary>Initial schema of the Invokable storage; written provider-neutrally (no database-specific column types), so it applies to the provider configured by the host.</summary>
[DbContext(typeof(StorageDbContext))]
[Migration("20261217150000_InitialCreate")]
public sealed class InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "JobTasks",
            columns: table => new
            {
                JobTaskId = table.Column<Guid>(nullable: false),
                JobId = table.Column<string>(nullable: false),
                SignalDate = table.Column<DateTime>(nullable: false),
                StartDate = table.Column<DateTime>(nullable: true),
                EndDate = table.Column<DateTime>(nullable: true),
                Status = table.Column<int>(nullable: false),
                StatusMessage = table.Column<string>(nullable: false),
                State = table.Column<string>(nullable: true),
                ResultJson = table.Column<string>(nullable: true),
                ArgumentsJson = table.Column<string>(nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_JobTasks", x => x.JobTaskId);
            });

        migrationBuilder.CreateIndex(
            name: "IX_JobTasks_JobId",
            table: "JobTasks",
            column: "JobId");

        migrationBuilder.CreateTable(
            name: "JournalEntries",
            columns: table => new
            {
                Id = table.Column<Guid>(nullable: false),
                JobTaskId = table.Column<Guid>(nullable: false),
                JobId = table.Column<string>(nullable: false),
                Timestamp = table.Column<DateTime>(nullable: false),
                Level = table.Column<int>(nullable: false),
                Message = table.Column<string>(nullable: false),
                StackTrace = table.Column<string>(nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_JournalEntries", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_JournalEntries_JobTaskId_Timestamp",
            table: "JournalEntries",
            columns: new[] { "JobTaskId", "Timestamp" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "JournalEntries");

        migrationBuilder.DropTable(
            name: "JobTasks");
    }
}
