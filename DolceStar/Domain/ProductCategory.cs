namespace DolceStar.Domain
{
    public class ProductCategory : SoftDelete
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Color { get; set; }
        public int Pos { get; set; }
    }
}
