using System;
using System.Collections.Generic;
using System.Text;

namespace DolceStar.Domain
{
    public class Sale
    {
        public int Id { get; set; }
        public int AccountId { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal Payment { get; set; }
        public decimal Change { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
