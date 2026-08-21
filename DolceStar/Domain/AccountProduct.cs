using System;
using System.Collections.Generic;
using System.Text;

namespace DolceStar.Domain
{
    public class AccountProduct
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int[] AddOnsIds { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
