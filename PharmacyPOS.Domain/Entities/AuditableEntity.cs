using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmacyPOS.Domain.Entities;

// Standard metadata for mutable business entities. Legacy records may have unknown provenance.
public abstract class AuditableEntity
{
    #region Audit
    [MaxLength(256)]
    public string AddedBy { get; set; } = string.Empty;

    [Column(TypeName = "datetime")]
    public DateTime AddedDate { get; set; }

    [MaxLength(64)]
    public string? AddedFromIp { get; set; }

    [MaxLength(256)]
    public string? UpdatedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? UpdatedDate { get; set; }

    [MaxLength(64)]
    public string? UpdatedFromIp { get; set; }
    #endregion
}
