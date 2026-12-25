using System.ComponentModel.DataAnnotations.Schema;

namespace Ecommerce.Domain.Entities;

public class UserAddress : IIntIdentity, ISoftDeletable
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int CityId { get; set; }
    public int DistrictId { get; set; }
    public string Zip { get; set; } = string.Empty;
    public string Detail { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;

    [ForeignKey(nameof(UserId))]
    public ApplicationUser User { get; set; } = null!;

    public bool IsDeleted { get; set; }
}
