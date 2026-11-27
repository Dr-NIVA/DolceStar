namespace DolceStar.Domain.Dtos
{
    public record LicenseStatusDto
    {
        public bool isActive { get; set; }
        public DateTime ExpirationDate { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
