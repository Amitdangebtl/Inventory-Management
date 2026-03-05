using System;
using System.Collections.Generic;

namespace InventoryManagementAPI.Models;

public partial class StockTransaction
{
    public int TransactionId { get; set; }

    public int ProductId { get; set; }

    public int ChangeQuantity { get; set; }

    public string TransactionType { get; set; } = null!;

    public DateTime? TransactionDate { get; set; }

    public virtual Product Product { get; set; } = null!;
}
