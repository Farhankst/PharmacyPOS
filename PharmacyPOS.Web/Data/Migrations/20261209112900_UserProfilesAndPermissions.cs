using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable
namespace PharmacyPOS.Web.Migrations;

public partial class UserProfilesAndPermissions : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(name: "FullName", table: "AspNetUsers",
            type: "nvarchar(150)", maxLength: 150, nullable: true);
        migrationBuilder.Sql("""
            INSERT INTO AspNetRoleClaims (RoleId, ClaimType, ClaimValue)
            SELECT r.Id, 'pharmacy.permission', p.Permission
            FROM AspNetRoles r
            CROSS JOIN (VALUES ('ProductRead'), ('Product.Create'), ('Product.Edit')) p(Permission)
            WHERE (r.NormalizedName = 'MANAGER' OR (r.NormalizedName = 'CASHIER' AND p.Permission = 'ProductRead'))
            AND NOT EXISTS (SELECT 1 FROM AspNetRoleClaims c WHERE c.RoleId = r.Id
                AND c.ClaimType = 'pharmacy.permission' AND c.ClaimValue = p.Permission);
            """);
    }
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("DELETE FROM AspNetRoleClaims WHERE ClaimType = 'pharmacy.permission';");
        migrationBuilder.DropColumn(name: "FullName", table: "AspNetUsers");
    }
}
