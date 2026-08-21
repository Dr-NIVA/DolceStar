namespace DolceStar.Domain
{
    public class TableGroup : SoftDelete
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Color { get; set; }
    }
}
