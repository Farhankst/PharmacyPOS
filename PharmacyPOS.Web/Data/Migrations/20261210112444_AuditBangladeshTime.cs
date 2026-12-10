using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable
namespace PharmacyPOS.Web.Migrations;

public partial class AuditBangladeshTime : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Preserve each event's original instant, changing only its stored offset.
        migrationBuilder.RenameColumn(
            name: "OccurredUtc", schema: "dbo", table: "AuditEvents", newName: "OccurredAt");
        migrationBuilder.Sql("""
            UPDATE dbo.AuditEvents
            SET OccurredAt = SWITCHOFFSET(OccurredAt, '+06:00')
            WHERE DATEPART(TZOFFSET, OccurredAt) <> 360;
            ALTER TABLE dbo.AuditEvents ADD CONSTRAINT CK_AuditEvents_BangladeshOffset
                CHECK (DATEPART(TZOFFSET, OccurredAt) = 360);
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            ALTER TABLE dbo.AuditEvents DROP CONSTRAINT CK_AuditEvents_BangladeshOffset;
            UPDATE dbo.AuditEvents
            SET OccurredAt = SWITCHOFFSET(OccurredAt, '+00:00')
            WHERE DATEPART(TZOFFSET, OccurredAt) <> 0;
            """);
        migrationBuilder.RenameColumn(
            name: "OccurredAt", schema: "dbo", table: "AuditEvents", newName: "OccurredUtc");
    }
}
