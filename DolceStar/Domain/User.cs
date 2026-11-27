namespace DolceStar.Domain
{
    public class User : SoftDelete
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Cellphone { get; set; }
        public string References { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public bool Admin { get; set; }
        public DateTime AddDate { get; set; }
    }
}
