using System;
using Bachend.Models.Enums;

namespace Bachend.Models.Entities;

public class WalletTransaction
{
    public Guid Id { get; set; }
    public WalletTransactionType Type { get; set; }
    public decimal Amount { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}


