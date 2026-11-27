namespace DolceStar.Domain
{
    public class License
    {
        public string LicenseId { get; set; }
        public string ClientId { get; set; }
        public DateTime ExpirationDate { get; set; }
        public bool Active { get; set; } = false;
    }
}
