using Contracts;
using MassTransit;
using PaymentService.Data;
using PaymentService.Models;

namespace PaymentService.Consumers
{
    public class UserCreatedConsumer : IConsumer<UserCreated>
    {
        private readonly PaymentDbContext _context;
        private readonly ILogger<UserCreatedConsumer> _logger;

        public UserCreatedConsumer(PaymentDbContext context, ILogger<UserCreatedConsumer> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Méthode appelée automatiquement par MassTransit lorsqu'un message "UserCreated" est reçu.
        /// </summary>
        public async Task Consume(ConsumeContext<UserCreated> context)
        {
            var message = context.Message;
            _logger.LogInformation("Création d'un portefeuille pour l'utilisateur {UserId}", message.UserId);

            // Initialisation automatique du profil de paiement pour le nouvel utilisateur.
            var wallet = new Wallet
            {
                UserId = message.UserId,
                Username = message.Username,
                Balance = 100 // Bonus de bienvenue offert automatiquement
            };

            _context.Wallets.Add(wallet);
            await _context.SaveChangesAsync();
        }
    }
}
