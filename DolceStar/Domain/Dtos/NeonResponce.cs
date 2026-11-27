namespace DolceStar.Domain.Dtos
{
    public record NeonResponce<T>
    {
        public int Code { get; set; }
        public bool IsValid { get; set; }
        public T Data { get; set; }
        public string ErrorMessage { get; set; }
    }
}
