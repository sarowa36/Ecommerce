using System.ComponentModel.DataAnnotations.Schema;

namespace Ecommerce.Domain.Entities;

public class ProductQuestion : IIntIdentity, ICreateDate, ISoftDeletable
{
    public int Id { get; set; }
    public int ProductId { get; set; }

    [ForeignKey(nameof(ProductId))]
    public Product Product { get; set; } = null!;

    public string UserId { get; set; } = string.Empty;

    [ForeignKey(nameof(UserId))]
    public ApplicationUser User { get; set; } = null!;

    public string QuestionText { get; set; } = string.Empty;
    public string? AnswerText { get; set; }
    public DateTime? AnsweredAt { get; set; }
    public DateTime CreateDate { get; set; }
    public bool IsDeleted { get; set; }
}
