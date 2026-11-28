using System;
using System.Collections.Generic;

namespace Labtask2_51568.Data.Entities;

public partial class Book
{
    public int BookId { get; set; }

    public string Title { get; set; } = null!;

    public string Author { get; set; } = null!;
}
