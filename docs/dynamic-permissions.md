# User and role management
Apply the new Identity migration after backing up the database:
```powershell
dotnet build
dotnet ef database update --project PharmacyPOS.Web --startup-project PharmacyPOS.Web --context PharmacyPOS.Web.Data.ApplicationDbContext
```
Existing accounts/password hashes are preserved. FullName is nullable; PhoneNumber already exists. The migration seeds claims for existing Manager (View/Create/Edit) and Cashier (View). Admin always has full access. No extra Modules or Permissions tables are needed: the implemented permission catalog is code-defined, role grants are stored in AspNetRoleClaims. Future modules must register and enforce their own permissions before appearing in the catalog.
Admin can list/search/page users, create or edit staff, assign one dynamic non-Admin role, disable/enable accounts and reset passwords. Admin can create, rename, assign Product permissions to, and delete unused non-Admin roles. Existing Admin is protected. Role changes invalidate affected sessions; sign in again. Account and role administration remain Admin-only. Product delete is not implemented and is deliberately absent.
Smoke tests: login as existing admin; create role with View only and staff with that role; verify list works and Create/Edit routes and API reject; enable Create only and verify Edit denied; rename role and verify membership remains; delete unused role and reject assigned role deletion; disable user and check old session; search and paginate. Verify existing products and login remain intact. Development passwords unchanged. Build/runtime tests must be performed locally. Rolling back this migration removes all new permission grants and FullName values; back up before rollback.
