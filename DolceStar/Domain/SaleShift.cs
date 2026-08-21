namespace DolceStar.Domain
{
    public class SaleShift
    {
        public int Id { get; set; }
        public decimal TotalSale { get; set; }
        public decimal TotalExpense { get; set; }
        public decimal InitialCash { get; set; }
        public decimal FinalCash { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; } = DateTime.MinValue;
        public string Message { get; set; }
        public bool Closed { get; set; }
    }
}
