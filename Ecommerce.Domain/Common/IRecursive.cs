using System.ComponentModel.DataAnnotations.Schema;

namespace Ecommerce.Domain.Common;

public interface IRecursive<T> where T : class, IRecursive<T>
{
    int? ParentId { get; set; }

    [ForeignKey(nameof(ParentId))]
    List<T> Childrens { get; set; }
}
