using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using System;

namespace Invokable.Storages.Migrations;

/// <summary>Adds the JobFeatures table for job-scoped and global features.</summary>
[DbContext(typeof(StorageDbContext))]
[Migration("20261217160000_AddJobFeatures")]
public sealed class AddJobFeatures : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "JobFeatures",
            columns: table => new
            {
                Id = table.Column<Guid>(nullable: false),
                JobId = table.Column<string>(nullable: true),
                FeatureKey = table.Column<string>(nullable: false),
                ConfigJson = table.Column<string>(nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_JobFeatures", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_JobFeatures_JobId_FeatureKey",
            table: "JobFeatures",
            columns: new[] { "JobId", "FeatureKey" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "JobFeatures");
    }
}
