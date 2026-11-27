namespace DolceStar.Domain
{
    public class Configuration
    {
        public int Id { get; set; }
        public string BusinessName { get; set; }
        public string RFC { get; set; }
        public string Cellphone { get; set; }
        public string Phone { get; set; } = "";
        public string State { get; set; }
        public string City { get; set; }
        public string Neighborhood { get; set; }
        public string Streat { get; set; }
        public string NumExt { get; set; }
        public string NumInt { get; set; } = "";
        public string CP { get; set; }
        public string Logo { get; set; }
        public string TicketPrinter { get; set; }
    }
}
