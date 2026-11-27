namespace DolceStar.Domain
{
    public class Product : SoftDelete
    {
        public int Id { get; set; }
        public int ProductCategoryId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public bool NeedStock { get; set; } = false;
        public int Stock { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
