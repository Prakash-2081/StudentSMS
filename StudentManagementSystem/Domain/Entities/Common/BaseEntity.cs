namespace Domain.Entities.Common
{
    public abstract class BaseEntity
    {
        public bool IsActive { get; set; } = true;
        public DateTimeOffset CreatedDate { get; set; }
        public DateTimeOffset? ModifiedDate { get; set; }
    }
}
