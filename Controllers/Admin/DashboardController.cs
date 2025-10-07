using System;
using System.Linq;
using System.Threading.Tasks;
using Bachend.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace Bachend.Controllers.Admin
{
    [ApiController]
    [Route("api/admin/dashboard")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public DashboardController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var instructorsCount = await _db.Instructors.CountAsync();
            var categoriesCount = await _db.Categories.CountAsync();
            var coursesCount = await _db.Courses.CountAsync();
            var recentCourses = await _db.Courses
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new { c.Id, c.Title, c.CreatedAt })
                .Take(5)
                .ToListAsync();

            // Wallet stats: totals and monthly series for current year
            var year = DateTime.UtcNow.Year;
            var tx = _db.WalletTransactions.AsNoTracking().Where(t => t.CreatedAt.Year == year);
            var totalDeposits = await tx.Where(t => t.Type == Models.Enums.WalletTransactionType.Deposit).SumAsync(t => (decimal?)t.Amount) ?? 0m;
            var totalWithdrawals = await tx.Where(t => t.Type == Models.Enums.WalletTransactionType.Withdrawal).SumAsync(t => (decimal?)t.Amount) ?? 0m;

            var months = Enumerable.Range(1, 12).ToArray();
            var depositSeries = await Task.WhenAll(months.Select(async m =>
                await tx.Where(t => t.Type == Models.Enums.WalletTransactionType.Deposit && t.CreatedAt.Month == m)
                        .SumAsync(t => (decimal?)t.Amount) ?? 0m));
            var withdrawalSeries = await Task.WhenAll(months.Select(async m =>
                await tx.Where(t => t.Type == Models.Enums.WalletTransactionType.Withdrawal && t.CreatedAt.Month == m)
                        .SumAsync(t => (decimal?)t.Amount) ?? 0m));

            return Ok(new
            {
                instructorsCount,
                categoriesCount,
                coursesCount,
                recentCourses,
                wallet = new
                {
                    year,
                    totalDeposits,
                    totalWithdrawals,
                    months,
                    depositSeries,
                    withdrawalSeries
                }
            });
        }
    }
}


