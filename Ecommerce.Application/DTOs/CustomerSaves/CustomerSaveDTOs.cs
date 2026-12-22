namespace Ecommerce.Application.DTOs.CustomerSaves;

public class CreateCustomerSaveDTO
{
    public string Name { get; set; } = string.Empty;
    public int? ProductId { get; set; }
}

public class UpdateCustomerSaveDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class DeleteCustomerSaveDTO
{
    public int SaveId { get; set; }
}

public class CreateCustomerSaveItemDTO
{
    public int CustomerSaveId { get; set; }
    public int ProductId { get; set; }
}

public class DeleteCustomerSaveItemDTO
{
    public int SaveId { get; set; }
    public int ProductId { get; set; }
}
