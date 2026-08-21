namespace DolceStar.Domain
{
    public class ProductCategory : SoftDelete
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Color { get; set; }
    }
}
