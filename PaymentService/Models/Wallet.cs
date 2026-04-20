using System.ComponentModel.DataAnnotations;

namespace PaymentService.Models
{
    public class Wallet
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public decimal Balance { get; set; } = 0;
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    }
}
