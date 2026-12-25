using Ecommerce.Application.Common.Models;
using Ecommerce.Application.DTOs.Addresses;
using Ecommerce.Application.DTOs.Categories;
using Ecommerce.Application.DTOs.CustomerSaves;
using Ecommerce.Application.DTOs.Products;
using Ecommerce.Application.ViewModels.Addresses;
using Ecommerce.Application.ViewModels.Auth;
using Ecommerce.Application.ViewModels.Categories;
using Ecommerce.Application.ViewModels.Common;
using Ecommerce.Application.ViewModels.Contact;
using Ecommerce.Application.ViewModels.CustomerSaves;
using Ecommerce.Application.ViewModels.OrderRefunds;
using Ecommerce.Application.ViewModels.Orders;
using Ecommerce.Application.ViewModels.Products;
using Ecommerce.Application.ViewModels.Questions;
using Ecommerce.Application.ViewModels.Reviews;
using Ecommerce.Application.ViewModels.ShoppingCart;
using Ecommerce.Domain.Entities;
using Ecommerce.Domain.ValueObjects;

namespace Ecommerce.Application.Mappings;

public static class MappingExtensions
{
    // Variations
    public static SelectedProductVariationVM ToVM(this SelectedProductVariation source) => new()
    {
        Id = source.Id,
        Name = source.Name,
        Value = source.Value
    };

    public static SelectedProductVariationVM ToVM(this CookieSelectedProductVariation source) => new()
    {
        Id = source.Id,
        Name = source.Name,
        Value = source.Value
    };

    public static SelectedProductVariation ToDomain(this CookieSelectedProductVariation source) => new()
    {
        Id = source.Id,
        Name = source.Name,
        Value = source.Value
    };

    // Auth / User
    public static GetUserVM ToGetUserVM(this ApplicationUser user, List<string> roles) => new()
    {
        Name = user.Name,
        Surname = user.Surname,
        PhoneNumber = user.PhoneNumber,
        Roles = roles
    };

    // Categories
    public static Category ToEntity(this CreateCategoryDTO dto) => new()
    {
        Name = dto.Name,
        ParentId = dto.ParentId
    };

    public static Category ApplyTo(this UpdateCategoryDTO dto, Category entity)
    {
        entity.Name = dto.Name;
        entity.ParentId = dto.ParentId;
        return entity;
    }

    public static CategoryListValueVM ToListValueVM(this Category category, HashSet<int>? visited = null)
    {
        visited ??= new HashSet<int>();
        if (!visited.Add(category.Id))
        {
            return new CategoryListValueVM
            {
                Id = category.Id,
                Name = category.Name,
                ParentId = category.ParentId,
                SortIndex = category.SortIndex
            };
        }

        return new CategoryListValueVM
        {
            Id = category.Id,
            Name = category.Name,
            ParentId = category.ParentId,
            SortIndex = category.SortIndex,
            Childrens = category.Childrens?
                .Where(x => !visited.Contains(x.Id))
                .Select(x => x.ToListValueVM(new HashSet<int>(visited)))
                .ToList() ?? new List<CategoryListValueVM>()
        };
    }

    public static CategoryUpdateVM ToUpdateVM(this Category category) => new()
    {
        Id = category.Id,
        Name = category.Name,
        ParentId = category.ParentId
    };

    // Products
    public static Product ToEntity(this CreateProductDTO dto) => new()
    {
        Name = dto.Name,
        Description = dto.Description,
        Price = dto.Price,
        CategoryId = dto.CategoryId,
        Variation = dto.Variation
    };

    public static Product ApplyTo(this UpdateProductDTO dto, Product entity)
    {
        entity.Name = dto.Name;
        entity.Description = dto.Description;
        entity.Price = dto.Price;
        entity.CategoryId = dto.CategoryId;
        entity.Variation = dto.Variation;
        return entity;
    }

    public static ListProductValueVM ToListValueVM(this Product product) => new()
    {
        Id = product.Id.ToString(),
        Name = product.Name,
        Price = product.Price,
        Image = product.Images.FirstOrDefault()
    };

    public static UpdateProductVM ToUpdateVM(this Product product) => new()
    {
        Id = product.Id,
        Name = product.Name,
        Description = product.Description,
        Price = product.Price,
        CategoryId = product.CategoryId,
        Images = product.Images,
        Variation = product.Variation
    };

    public static GetProductValueVM ToGetValueVM(this Product product) => new()
    {
        Id = product.Id.ToString(),
        Name = product.Name,
        Price = product.Price,
        Images = product.Images,
        Variation = product.Variation,
        CategoryId = product.CategoryId,
        Description = product.Description
    };

    // Addresses
    public static UserAddress ToEntity(this CreateAddressDTO dto) => new()
    {
        Name = dto.Name.Trim(),
        CityId = dto.CityId,
        DistrictId = dto.DistrictId,
        Zip = NormalizeZip(dto.Zip),
        Detail = dto.Detail.Trim()
    };

    public static UserAddress ToEntity(this UpdateAddressDTO dto) => new()
    {
        Id = dto.Id,
        Name = dto.Name.Trim(),
        CityId = dto.CityId,
        DistrictId = dto.DistrictId,
        Zip = NormalizeZip(dto.Zip),
        Detail = dto.Detail.Trim()
    };

    public static AddressListValueVM ToListValueVM(this UserAddress address) => new()
    {
        Id = address.Id,
        Name = address.Name,
        CityId = address.CityId,
        DistrictId = address.DistrictId,
        Zip = NormalizeZip(address.Zip),
        Detail = address.Detail
    };

    private static string NormalizeZip(string? zip)
    {
        if (string.IsNullOrWhiteSpace(zip))
            return string.Empty;
        var trimmed = zip.Trim();
        return trimmed.All(char.IsDigit) && trimmed.Length < 5
            ? trimmed.PadLeft(5, '0')
            : trimmed;
    }

    // Customer Saves
    public static CustomerSave ToEntity(this CreateCustomerSaveDTO dto) => new()
    {
        Name = dto.Name,
        Items = dto.ProductId.HasValue
            ? new List<CustomerSaveItem> { new() { ProductId = dto.ProductId.Value } }
            : new List<CustomerSaveItem>()
    };

    public static CustomerSave ApplyTo(this UpdateCustomerSaveDTO dto, CustomerSave entity)
    {
        entity.Name = dto.Name;
        return entity;
    }

    public static CustomerSaveVM ToVM(this CustomerSave save) => new()
    {
        Id = save.Id,
        Name = save.Name,
        Items = save.Items?.Select(x => x.ToVM()).ToList() ?? new List<CustomerSaveItemVM>()
    };

    public static CustomerSaveItemVM ToVM(this CustomerSaveItem item) => new()
    {
        Id = item.Id,
        Product = item.Product != null
            ? new CustomerSaveItemProductVM
            {
                Id = item.Product.Id,
                Name = item.Product.Name,
                Price = item.Product.Price,
                Images = item.Product.Images
            }
            : null!
    };

    // Orders
    public static UserOrderVM ToUserOrderVM(this Order order) => new()
    {
        Id = order.Id,
        OrderItems = order.OrderItems?.Select(x => x.ToUserOrderItemVM()).ToList() ?? new List<UserOrderItemVM>(),
        TotalPrice = order.TotalPrice,
        Discount = Math.Max(0m, order.TotalPrice - order.PaidPrice),
        PaidPrice = order.PaidPrice,
        CargoCode = order.CargoCode,
        OrderStatus = order.OrderStatus,
        CreateDate = order.CreateDate,
        DeliveredDate = order.DeliveredDate,
        Address = order.Address?.ToListValueVM(),
        TargetName = order.TargetName,
        TargetPhone = order.TargetPhone
    };

    public static UserOrderItemVM ToUserOrderItemVM(this OrderItem item) => new()
    {
        Id = item.Id,
        ProductId = item.ProductId,
        ProductName = item.ProductName,
        ProductImage = item.ProductImage,
        Price = item.Price,
        Quantity = item.Quantity,
        RefundableQuantity = item.RefundableQuantity,
        OrderItemStatus = item.OrderItemStatus,
        Variation = item.Variation?.Select(x => x.ToVM()).ToList() ?? new List<SelectedProductVariationVM>()
    };

    // Order Refunds
    public static AdminOrderRefundVM ToAdminVM(this OrderRefund refund) => new()
    {
        Id = refund.Id,
        RefundItems = refund.OrderRefundOrderItems?.Select(x => x.OrderItem.ToAdminRefundItemVM(x.ItemQuantity)).ToList() ?? new List<AdminOrderRefundItemVM>(),
        TotalRefundAmount = refund.TotalRefundAmount,
        CreateDate = refund.CreateDate,
        OrderRefundStatus = refund.OrderRefundStatus,
        UserMessage = refund.UserMessage,
        SellerResponse = refund.SellerResponse,
        CargoCode = refund.CargoCode
    };

    public static AdminOrderRefundItemVM ToAdminRefundItemVM(this OrderItem item, int refundedQuantity) => new()
    {
        Id = item.Id,
        ProductId = item.ProductId,
        ProductName = item.ProductName,
        ProductImage = item.ProductImage,
        Price = item.Price,
        Quantity = refundedQuantity,
        Variation = item.Variation?.Select(x => x.ToVM()).ToList() ?? new List<SelectedProductVariationVM>()
    };

    public static UserOrderRefundVM ToUserVM(this OrderRefund refund) => new()
    {
        Id = refund.Id,
        RefundItems = refund.OrderRefundOrderItems?.Select(x => x.OrderItem.ToUserRefundItemVM(x.ItemQuantity)).ToList() ?? new List<UserOrderRefundItemVM>(),
        TotalRefundAmount = refund.TotalRefundAmount,
        CreateDate = refund.CreateDate,
        OrderRefundStatus = refund.OrderRefundStatus,
        UserMessage = refund.UserMessage,
        SellerResponse = refund.SellerResponse,
        CargoCode = refund.CargoCode
    };

    public static UserOrderRefundItemVM ToUserRefundItemVM(this OrderItem item, int refundedQuantity) => new()
    {
        Id = item.Id,
        ProductId = item.ProductId,
        ProductName = item.ProductName,
        ProductImage = item.ProductImage,
        Price = item.Price,
        Quantity = refundedQuantity,
        Variation = item.Variation?.Select(x => x.ToVM()).ToList() ?? new List<SelectedProductVariationVM>()
    };

    // Reviews
    public static ProductReviewVM ToVM(this ProductReview review, string? currentUserId) => new()
    {
        Id = review.Id,
        ProductId = review.ProductId,
        UserName = MaskFullName(review.User?.Name, review.User?.Surname),
        Rating = review.Rating,
        Comment = review.Comment,
        CreateDate = review.CreateDate,
        HelpfulCount = review.Votes?.Count(v => v.IsHelpful) ?? 0,
        NotHelpfulCount = review.Votes?.Count(v => !v.IsHelpful) ?? 0,
        UserVote = string.IsNullOrEmpty(currentUserId)
            ? null
            : review.Votes?.FirstOrDefault(v => v.UserId == currentUserId)?.IsHelpful,
        IsOwner = !string.IsNullOrEmpty(currentUserId) && review.UserId == currentUserId
    };

    // Questions
    public static ProductQuestionVM ToVM(this ProductQuestion question) => new()
    {
        Id = question.Id,
        ProductId = question.ProductId,
        UserName = MaskFullName(question.User?.Name, question.User?.Surname),
        QuestionText = question.QuestionText,
        AnswerText = question.AnswerText,
        CreateDate = question.CreateDate,
        AnsweredAt = question.AnsweredAt
    };

    public static UserProductQuestionVM ToUserVM(this ProductQuestion question) => new()
    {
        Id = question.Id,
        ProductId = question.ProductId,
        UserName = MaskFullName(question.User?.Name, question.User?.Surname),
        QuestionText = question.QuestionText,
        AnswerText = question.AnswerText,
        CreateDate = question.CreateDate,
        AnsweredAt = question.AnsweredAt,
        ProductName = question.Product?.Name ?? string.Empty,
        ProductImage = question.Product?.Images.FirstOrDefault()
    };

    public static AdminProductQuestionVM ToAdminVM(this ProductQuestion question) => new()
    {
        Id = question.Id,
        ProductId = question.ProductId,
        UserName = $"{question.User?.Name} {question.User?.Surname}".Trim(),
        UserEmail = question.User?.Email ?? string.Empty,
        QuestionText = question.QuestionText,
        AnswerText = question.AnswerText,
        CreateDate = question.CreateDate,
        AnsweredAt = question.AnsweredAt,
        ProductName = question.Product?.Name ?? string.Empty,
        ProductImage = question.Product?.Images.FirstOrDefault()
    };

    // Contact Messages
    public static ContactMessageVM ToVM(this ContactMessage message) => new()
    {
        Id = message.Id,
        Name = message.Name,
        Surname = message.Surname,
        Phone = message.Phone,
        Email = message.Email,
        Subject = message.Subject,
        Message = message.Message,
        IsRead = message.IsRead,
        CreateDate = message.CreateDate
    };

    private static string MaskFullName(string? name, string? surname)
    {
        static string MaskPart(string? s)
        {
            if (string.IsNullOrWhiteSpace(s)) return "***";
            var trimmed = s.Trim();
            return trimmed.Length <= 1 ? trimmed : trimmed[0] + new string('*', Math.Min(5, trimmed.Length - 1));
        }

        return $"{MaskPart(name)} {MaskPart(surname)}".Trim();
    }

    // Shopping Cart
    public static ShoppingCartItemValueVM ToVM(this ShoppingCartItem item) => new()
    {
        Id = item.Id,
        ProductId = item.ProductId,
        ProductImage = item.Product?.Images.FirstOrDefault(),
        ProductName = item.Product?.Name ?? string.Empty,
        ProductPrice = item.Product?.Price ?? 0,
        Quantity = item.Quantity,
        Variation = item.Variation?.Select(x => x.ToVM()).ToList() ?? new List<SelectedProductVariationVM>()
    };
}
