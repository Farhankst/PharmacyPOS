using Microsoft.EntityFrameworkCore;
using PharmacyPOS.Application.Interfaces;
using PharmacyPOS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyPOS.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext, IApplicationDbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options, BusinessAuditContext? audit = null) : base(options)
        {
            _audit = audit;
        }

        private readonly BusinessAuditContext? _audit;

        public DbSet<Product> Products => Set<Product>();

        private void StampAuditFields()
        {
            ChangeTracker.DetectChanges();
            foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
            {
                if (entry.State != EntityState.Added && entry.State != EntityState.Modified)
                    continue;

                if (_audit?.UserName is not { } username)
                    throw new InvalidOperationException("Business audit actor must be set before saving.");

                if (entry.State == EntityState.Added)
                {
                    entry.Entity.AddedBy = username;
                    entry.Entity.AddedDate = _audit.LocalTime;
                    entry.Entity.AddedFromIp = _audit.IpAddress;
                    entry.Entity.UpdatedBy = null;
                    entry.Entity.UpdatedDate = null;
                    entry.Entity.UpdatedFromIp = null;
                }
                else
                {
                    // Never overwrite original creation metadata during an update.
                    entry.Property(x => x.AddedBy).IsModified = false;
                    entry.Property(x => x.AddedDate).IsModified = false;
                    entry.Property(x => x.AddedFromIp).IsModified = false;
                    entry.Entity.UpdatedBy = username;
                    entry.Entity.UpdatedDate = _audit.LocalTime;
                    entry.Entity.UpdatedFromIp = _audit.IpAddress;
                }
            }
        }

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            StampAuditFields();
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            StampAuditFields();
            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }
    }
}
