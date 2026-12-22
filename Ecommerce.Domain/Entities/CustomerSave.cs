using System.ComponentModel.DataAnnotations.Schema;

namespace Ecommerce.Domain.Entities;

public class CustomerSave : IIntIdentity
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;

    [ForeignKey(nameof(UserId))]
    public ApplicationUser User { get; set; } = null!;

    public List<CustomerSaveItem> Items { get; set; } = new();
}
