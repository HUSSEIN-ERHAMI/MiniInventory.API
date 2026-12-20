using System;
using System.Collections.Generic;

namespace MiniInventory.API.Models;

public partial class StockTransaction
{
    public int StockTransactionId { get; set; }

    public int ProductId { get; set; }

    public string TransactionType { get; set; } = null!;

    public int Quantity { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Product Product { get; set; } = null!;
}
