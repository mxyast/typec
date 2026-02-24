using System;

namespace Entities.Concreate;

public class ProductImage
{
    public Guid Id { get; set; }
    public int ImageId { get; set; } // XML id
    public string ? Path { get; set; }
    public string ? Name { get; set; }
    public string ? Extension { get; set; }
    public bool IsMain { get; set; }
    public bool IsActive { get; set; }
    public int Rank { get; set; }

    public Guid ProductId { get; set; }
    public Product ? Product { get; set; }
}
