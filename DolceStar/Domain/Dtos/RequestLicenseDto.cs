namespace DolceStar.Domain.Dtos
{
    public record RequestLicenseDto
    {
        public string LicenseId { get; set; }
        public string ClientId { get; set; }
    }
}
