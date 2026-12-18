using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Invokable.Storages.Migrations;

/// <summary>Adds the JobDefinitions table for the operational state of jobs.</summary>
[DbContext(typeof(StorageDbContext))]
[Migration("20261218080000_AddJobDefinitions")]
public sealed class AddJobDefinitions : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "JobDefinitions",
            columns: table => new
            {
                JobId = table.Column<string>(nullable: false),
                Name = table.Column<string>(nullable: false),
                Enabled = table.Column<bool>(nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_JobDefinitions", x => x.JobId);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "JobDefinitions");
    }
}
