using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable
namespace PharmacyPOS.Infrastructure.Migrations;

public partial class ProductAuditFields : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>("AddedBy", "Products", type: "nvarchar(256)", maxLength: 256, nullable: true);
        migrationBuilder.AddColumn<DateTime>("AddedDate", "Products", type: "datetime", nullable: true);
        migrationBuilder.AddColumn<string>("AddedFromIp", "Products", type: "nvarchar(64)", maxLength: 64, nullable: true);
        migrationBuilder.AddColumn<string>("UpdatedBy", "Products", type: "nvarchar(256)", maxLength: 256, nullable: true);
        migrationBuilder.AddColumn<DateTime>("UpdatedDate", "Products", type: "datetime", nullable: true);
        migrationBuilder.AddColumn<string>("UpdatedFromIp", "Products", type: "nvarchar(64)", maxLength: 64, nullable: true);

        // Historical creation metadata is not necessarily recoverable.
        // Use an explicit legacy marker and a documented sentinel, never pretend
        // the migration operator or migration time was the original creator.
        migrationBuilder.Sql("""
            UPDATE dbo.Products SET AddedBy = N'LEGACY_UNKNOWN',
                AddedDate = CONVERT(datetime, '17530101', 112)
            WHERE AddedBy IS NULL OR AddedDate IS NULL;
            """);
        migrationBuilder.AlterColumn<string>("AddedBy", "Products", type: "nvarchar(256)", maxLength: 256,
            nullable: false, oldClrType: typeof(string), oldType: "nvarchar(256)", oldMaxLength: 256, oldNullable: true);
        migrationBuilder.AlterColumn<DateTime>("AddedDate", "Products", type: "datetime",
            nullable: false, oldClrType: typeof(DateTime), oldType: "datetime", oldNullable: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        foreach (var column in new[] { "AddedBy", "AddedDate", "AddedFromIp", "UpdatedBy", "UpdatedDate", "UpdatedFromIp" })
            migrationBuilder.DropColumn(column, "Products");
    }
}
