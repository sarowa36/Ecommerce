namespace Ecommerce.Application.ViewModels.Categories;

public class CategoryListValueVM
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? ParentId { get; set; }
    public int SortIndex { get; set; }
    public List<CategoryListValueVM> Childrens { get; set; } = new();
}

public class CategoryUpdateVM
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? ParentId { get; set; }
}
