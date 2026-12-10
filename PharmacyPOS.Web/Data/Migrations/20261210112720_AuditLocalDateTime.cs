using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable
namespace PharmacyPOS.Web.Migrations;

public partial class AuditLocalDateTime : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Previous migration normalized every value to +06:00. SQL Server
        // preserves the local date/time when converting datetimeoffset to datetime2.
        migrationBuilder.Sql("""
            ALTER TABLE dbo.AuditEvents DROP CONSTRAINT CK_AuditEvents_BangladeshOffset;
            DROP INDEX IX_AuditEvents_Date ON dbo.AuditEvents;
            DROP INDEX IX_AuditEvents_Category_Date ON dbo.AuditEvents;
            DROP INDEX IX_AuditEvents_Actor_Date ON dbo.AuditEvents;
            DROP INDEX IX_AuditEvents_Module_Date ON dbo.AuditEvents;
            ALTER TABLE dbo.AuditEvents ALTER COLUMN OccurredAt datetime2(3) NOT NULL;
            CREATE INDEX IX_AuditEvents_Date ON dbo.AuditEvents (OccurredAt DESC, Id DESC);
            CREATE INDEX IX_AuditEvents_Category_Date ON dbo.AuditEvents (Category, OccurredAt DESC, Id DESC);
            CREATE INDEX IX_AuditEvents_Actor_Date ON dbo.AuditEvents (ActorUserName, OccurredAt DESC);
            CREATE INDEX IX_AuditEvents_Module_Date ON dbo.AuditEvents (Module, OccurredAt DESC);
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // SQL Server assigns +00:00 when converting datetime2 to datetimeoffset.
        // Attach +06:00 to the existing local clock without shifting it.
        migrationBuilder.Sql("""
            DROP INDEX IX_AuditEvents_Date ON dbo.AuditEvents;
            DROP INDEX IX_AuditEvents_Category_Date ON dbo.AuditEvents;
            DROP INDEX IX_AuditEvents_Actor_Date ON dbo.AuditEvents;
            DROP INDEX IX_AuditEvents_Module_Date ON dbo.AuditEvents;
            ALTER TABLE dbo.AuditEvents ALTER COLUMN OccurredAt datetimeoffset(7) NOT NULL;
            UPDATE dbo.AuditEvents
            SET OccurredAt = TODATETIMEOFFSET(CAST(OccurredAt AS datetime2(3)), '+06:00');
            ALTER TABLE dbo.AuditEvents ADD CONSTRAINT CK_AuditEvents_BangladeshOffset
                CHECK (DATEPART(TZOFFSET, OccurredAt) = 360);
            CREATE INDEX IX_AuditEvents_Date ON dbo.AuditEvents (OccurredAt DESC, Id DESC);
            CREATE INDEX IX_AuditEvents_Category_Date ON dbo.AuditEvents (Category, OccurredAt DESC, Id DESC);
            CREATE INDEX IX_AuditEvents_Actor_Date ON dbo.AuditEvents (ActorUserName, OccurredAt DESC);
            CREATE INDEX IX_AuditEvents_Module_Date ON dbo.AuditEvents (Module, OccurredAt DESC);
            """);
    }
}
