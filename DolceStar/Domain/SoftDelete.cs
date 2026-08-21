namespace DolceStar.Domain
{
    public class SoftDelete
    {
        public bool Deleted { get; set; } = false;
        public int DeletedBy { get; set; } = 0;
        public DateTime DeletedAt { get; set; } = DateTime.MinValue;
    }
}
