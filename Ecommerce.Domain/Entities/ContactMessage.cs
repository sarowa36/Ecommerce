namespace Ecommerce.Domain.Entities;

public class ContactMessage : IIntIdentity, ICreateDate, ISoftDeletable
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime CreateDate { get; set; }
    public bool IsDeleted { get; set; }
}
