using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using System;

namespace Invokable.Storages.Migrations;

/// <summary>Adds the LastSeenAt stamp to the job definitions; a set timestamp marks the definition as orphaned.</summary>
[DbContext(typeof(StorageDbContext))]
[Migration("20261218120000_AddJobDefinitionStamps")]
public sealed class AddJobDefinitionStamps : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<DateTime>(
            name: "LastSeenAt",
            table: "JobDefinitions",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "LastSeenAt",
            table: "JobDefinitions");
    }
}
