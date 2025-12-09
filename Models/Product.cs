using System;
using System.Collections.Generic;

namespace ClothingStore.Api.Models;

public partial class Product
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Description { get; set; } = null!;

    public decimal Price { get; set; }

    public int Stock { get; set; }

    public string Size { get; set; } = null!;

    public string Color { get; set; } = null!;

    public string? Image { get; set; }
}
