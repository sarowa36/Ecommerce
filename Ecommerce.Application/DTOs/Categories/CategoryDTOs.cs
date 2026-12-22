namespace Ecommerce.Application.DTOs.Categories;

public class CreateCategoryDTO
{
    public string Name { get; set; } = string.Empty;
    public int? ParentId { get; set; }
}

public class UpdateCategoryDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? ParentId { get; set; }
}
