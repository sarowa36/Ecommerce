namespace Ecommerce.Domain.Common;

public interface ISoftDeletable
{
    bool IsDeleted { get; set; }
}
