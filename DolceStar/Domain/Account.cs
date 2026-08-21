namespace DolceStar.Domain
{
    public class Account
    {
        public int Id { get; set; }
        public int SaleShiftId { get; set; }
        public int TableId { get; set; }
        public List<int> AccountProductsIds { get; set; }
        public decimal Subtotal { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool Active { get; set; }
    }
}
