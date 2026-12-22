using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using System;

namespace Invokable.Storages.Migrations;

/// <summary>Adds the runtime-changeable limits to the job definitions: the maximum number of parallel executions and the maximum number of waiting executions.</summary>
[DbContext(typeof(StorageDbContext))]
[Migration("20261221100000_AddJobDefinitionLimits")]
public sealed class AddJobDefinitionLimits : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "MaxConcurrency",
            table: "JobDefinitions",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "MaxQueueDepth",
            table: "JobDefinitions",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "MaxQueueDepth",
            table: "JobDefinitions");

        migrationBuilder.DropColumn(
            name: "MaxConcurrency",
            table: "JobDefinitions");
    }
}
