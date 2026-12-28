using System.Collections.Generic;

namespace ConsoleApp2.Models
{
    public class Order
    {
        public int Id { get; set; }
        public List<Item> Items { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
