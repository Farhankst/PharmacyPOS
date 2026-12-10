using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable
namespace PharmacyPOS.Web.Migrations;

public partial class AuditSqlDateTime : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            DROP INDEX IX_AuditEvents_Date ON dbo.AuditEvents;
            DROP INDEX IX_AuditEvents_Category_Date ON dbo.AuditEvents;
            DROP INDEX IX_AuditEvents_Actor_Date ON dbo.AuditEvents;
            DROP INDEX IX_AuditEvents_Module_Date ON dbo.AuditEvents;
            ALTER TABLE dbo.AuditEvents ALTER COLUMN OccurredAt datetime NOT NULL;
            CREATE INDEX IX_AuditEvents_Date ON dbo.AuditEvents (OccurredAt DESC, Id DESC);
            CREATE INDEX IX_AuditEvents_Category_Date ON dbo.AuditEvents (Category, OccurredAt DESC, Id DESC);
            CREATE INDEX IX_AuditEvents_Actor_Date ON dbo.AuditEvents (ActorUserName, OccurredAt DESC);
            CREATE INDEX IX_AuditEvents_Module_Date ON dbo.AuditEvents (Module, OccurredAt DESC);
            """);
    }
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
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
}
