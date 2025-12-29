using System;
using System.ComponentModel.DataAnnotations;

namespace Lab11.Models
{
    public class StockPrice
    {
        [Key]
        public int Id { get; set; }
        public string Ticker { get; set; } = null!;
        public decimal Price { get; set; }
        public DateTime Timestamp { get; set; }
    }
}

