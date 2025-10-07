using System;
using System.Linq;
using System.Threading.Tasks;
using Bachend.Data;
using Bachend.Models.Entities;
using Bachend.Models.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Bachend.Services;

namespace Bachend.Controllers.Users
{
    [ApiController]
    [Route("api/user")]
    public class CheckoutController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly IEmailSender _emailSender;

        public CheckoutController(ApplicationDbContext db, IEmailSender emailSender)
        {
            _db = db;
            _emailSender = emailSender;
        }

        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout([FromQuery] Guid userId)
        {
            if (userId == Guid.Empty) return BadRequest("userId is required.");
            var cartItems = await _db.ShoppingCartItems.Where(i => i.UserId == userId).ToListAsync();
            if (!cartItems.Any()) return BadRequest("Cart is empty.");

            var courses = await _db.Courses.Where(c => cartItems.Select(i => i.CourseId).Contains(c.Id)).ToListAsync();
            var total = courses.Sum(c => c.Price);
            var tax = Math.Round(total * 0.15m, 2);

            var order = new Order
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                TotalAmount = total,
                Tax = tax,
                Status = OrderStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };
            _db.Orders.Add(order);
            _db.OrderDetails.AddRange(courses.Select(c => new OrderDetail
            {
                Id = Guid.NewGuid(),
                OrderId = order.Id,
                CourseId = c.Id,
                Price = c.Price
            }));

            await _db.SaveChangesAsync();
            return Ok(new { order.Id, order.TotalAmount, order.Tax, order.Status });
        }

        [HttpPost("payment/success")]
        public async Task<IActionResult> PaymentSuccess([FromQuery] Guid orderId)
        {
            var order = await _db.Orders.FindAsync(orderId);
            if (order == null) return NotFound();
            order.Status = OrderStatus.Paid;

            // Clear cart
            var items = _db.ShoppingCartItems.Where(i => i.UserId == order.UserId);
            _db.ShoppingCartItems.RemoveRange(items);

            // Record wallet transaction (deposit)
            _db.WalletTransactions.Add(new WalletTransaction
            {
                Id = Guid.NewGuid(),
                Type = WalletTransactionType.Deposit,
                Amount = order.TotalAmount + order.Tax,
                CreatedAt = DateTime.UtcNow
            });

            await _db.SaveChangesAsync();

            // best-effort email to user
            try
            {
                var user = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == order.UserId);
                if (user != null)
                {
                    await _emailSender.SendAsync(user.Email, "Payment Success", "<p>Thank you for your purchase! 🎉 Your courses are now available in your dashboard. Best of luck on your learning journey</p>");
                }
            }
            catch { }
            return Ok(new { message = "Thank you for your purchase! 🎉 Your courses are now available in your dashboard. Best of luck on your learning journey" });
        }
    }
}


