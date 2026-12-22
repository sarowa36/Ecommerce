using System.ComponentModel.DataAnnotations.Schema;

namespace Ecommerce.Domain.Entities;

public class CustomerSaveItem : IIntIdentity
{
    public int Id { get; set; }
    public int CustomerSaveId { get; set; }

    [ForeignKey(nameof(CustomerSaveId))]
    public CustomerSave CustomerSave { get; set; } = null!;

    public int ProductId { get; set; }

    [ForeignKey(nameof(ProductId))]
    public Product Product { get; set; } = null!;
}
