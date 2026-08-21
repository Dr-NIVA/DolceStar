namespace DolceStar.Domain
{
    public class Table: SoftDelete
    {
        public int Id { get; set; }
        public int TemporalAccountId { get; set; }
        public int TableGroupId { get; set; }
        public string Name { get; set; }
        public tableStatus Status { get; set; }
    }

    public enum tableStatus
    {
        Available,
        Occupied,
        Reserved,
        Joined
    }
}
