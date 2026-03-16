namespace WebStore.Domain.Entities
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public ActivityInfo Activity { get; set; } = null!;
    }
}
