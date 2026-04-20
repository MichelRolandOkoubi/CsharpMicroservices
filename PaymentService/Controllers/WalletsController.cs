using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PaymentService.Data;

namespace PaymentService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WalletsController : ControllerBase
    {
        private readonly PaymentDbContext _context;

        public WalletsController(PaymentDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetWallets()
        {
            return Ok(await _context.Wallets.ToListAsync());
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetWalletByUserId(int userId)
        {
            var wallet = await _context.Wallets.FirstOrDefaultAsync(w => w.UserId == userId);
            if (wallet == null) return NotFound();
            return Ok(wallet);
        }
    }
}
