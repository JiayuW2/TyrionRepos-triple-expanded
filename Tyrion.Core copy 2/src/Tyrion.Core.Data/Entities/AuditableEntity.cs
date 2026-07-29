namespace Tyrion.Core.Data.Entities
{
    /// <summary>
    /// Extends BaseEntity with audit tracking properties for user attribution.
    /// </summary>
    public abstract class AuditableEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the identifier of the user who created this entity.
        /// </summary>
        public string CreatedBy { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the user who last modified this entity.
        /// </summary>
        public string ModifiedBy { get; set; }
    }
}
