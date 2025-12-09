using System;
using System.Collections.Generic;

namespace ClothingStore.Api.Models;

public partial class Cart
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public decimal Price { get; set; }

    public int Amount { get; set; }

    public string? Image { get; set; }

    public int UserId { get; set; }

    public virtual User User { get; set; } = null!;
}
