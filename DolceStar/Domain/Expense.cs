namespace DolceStar.Domain
{
    public class Expense : SoftDelete
    {
        public int Id { get; set; }
        public int SaleShiftId { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; }
        public DateTime Date { get; set; }
    }
}
