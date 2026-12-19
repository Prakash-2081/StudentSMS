namespace Domain.Entities.Common
{
    public abstract class BaseEntity
    {
        public bool IsDeleted { get; set; }
        public bool IsActice { get; set; }
        public DateTimeOffset CreatedDate { get; set; }
        public DateTimeOffset? ModifiedDate { get; set; }
    }
}
