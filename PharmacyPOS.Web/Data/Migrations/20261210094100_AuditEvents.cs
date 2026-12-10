using Microsoft.EntityFrameworkCore.Migrations;
#nullable disable
namespace PharmacyPOS.Web.Migrations;
public partial class AuditEvents : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            CREATE TABLE dbo.AuditEvents (
                Id bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_AuditEvents PRIMARY KEY,
                OccurredUtc datetimeoffset(7) NOT NULL,
                Category nvarchar(32) NOT NULL,
                Module nvarchar(64) NOT NULL,
                Action nvarchar(64) NOT NULL,
                Outcome nvarchar(32) NOT NULL,
                ActorUserId nvarchar(450) NULL,
                ActorUserName nvarchar(256) NULL,
                EntityId nvarchar(450) NULL,
                OldValues nvarchar(max) NULL,
                NewValues nvarchar(max) NULL,
                Detail nvarchar(500) NULL,
                IpAddress nvarchar(64) NULL,
                UserAgent nvarchar(512) NULL,
                TraceId nvarchar(128) NULL,
                Source nvarchar(32) NOT NULL
            );
            CREATE INDEX IX_AuditEvents_Date ON dbo.AuditEvents (OccurredUtc DESC, Id DESC);
            CREATE INDEX IX_AuditEvents_Category_Date ON dbo.AuditEvents (Category, OccurredUtc DESC, Id DESC);
            CREATE INDEX IX_AuditEvents_Actor_Date ON dbo.AuditEvents (ActorUserName, OccurredUtc DESC);
            CREATE INDEX IX_AuditEvents_Module_Date ON dbo.AuditEvents (Module, OccurredUtc DESC);
            """);
    }
    protected override void Down(MigrationBuilder migrationBuilder) =>
        migrationBuilder.Sql("DROP TABLE dbo.AuditEvents;");
}
