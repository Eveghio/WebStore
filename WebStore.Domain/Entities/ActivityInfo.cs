namespace WebStore.Domain.Entities
{
    public class ActivityInfo
    {
        public bool IsActive { get; set; } = true;
        public DateTime CreateDate { get; set; }
        public DateTime UpdateDate { get; set; }
    }
}
