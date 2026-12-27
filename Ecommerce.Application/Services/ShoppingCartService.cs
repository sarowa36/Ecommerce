using Ecommerce.Application.Abstractions.Persistence;
using Ecommerce.Application.Abstractions.Persistence.Repositories;
using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Models;
using Ecommerce.Application.Common.Results;
using Ecommerce.Application.Mappings;
using Ecommerce.Application.ViewModels.ShoppingCart;
using Ecommerce.Domain.Common;
using Ecommerce.Domain.Entities;
using Ecommerce.Domain.ValueObjects;

namespace Ecommerce.Application.Services;

public class ShoppingCartService : IShoppingCartService
{
    private const int MaxItemQuantity = 99;

    private readonly ICookieCartStorage _cookieCartStorage;
    private readonly IProductRepository _productRepository;
    private readonly IShoppingCartItemRepository _shoppingCartItemRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IServiceErrorContainer _errorContainer;

    public ShoppingCartService(
        ICookieCartStorage cookieCartStorage,
        IProductRepository productRepository,
        IShoppingCartItemRepository shoppingCartItemRepository,
        IUnitOfWork unitOfWork,
        IServiceErrorContainer errorContainer)
    {
        _cookieCartStorage = cookieCartStorage;
        _productRepository = productRepository;
        _shoppingCartItemRepository = shoppingCartItemRepository;
        _unitOfWork = unitOfWork;
        _errorContainer = errorContainer;
    }

    public async Task AddOrUpdateToCookieAsync(int productId, int quantity, Dictionary<string, string> variation)
    {
        variation = NormalizeVariation(variation);
        if (quantity is <= 0 or > MaxItemQuantity)
        {
            _errorContainer.AddModelOnlyError($"Quantity must be between 1 and {MaxItemQuantity}.");
            return;
        }

        var product = await _productRepository.GetByIdAsync(productId);
        if (product == null)
        {
            _errorContainer.AddModelOnlyError("Product not found");
            return;
        }

        if (!IsVariationValid(product, variation))
        {
            _errorContainer.AddModelOnlyError("Please select all variations");
            return;
        }

        var availableStock = ProductStockHelper.GetAvailableStock(product, variation);
        if (availableStock <= 0)
        {
            _errorContainer.AddModelOnlyError("This product option is currently out of stock.");
            return;
        }

        var cookieCart = _cookieCartStorage.GetCart();
        var existingItem = cookieCart.FirstOrDefault(x =>
            x.ProductId == productId
            && (x.Variation ?? new List<CookieSelectedProductVariation>())
                .Select(y => new KeyValuePair<string, string>(y.Id, y.Value))
                .OrderBy(y => y.Key)
                .SequenceEqual(variation.OrderBy(y => y.Key)));

        var targetQuantity = (existingItem?.Quantity ?? 0) + quantity;
        if (targetQuantity > availableStock)
        {
            _errorContainer.AddModelOnlyError($"Only {availableStock} item(s) available in stock.");
            return;
        }

        if (existingItem != null)
        {
            existingItem.Quantity = Math.Min(MaxItemQuantity, targetQuantity);
        }
        else
        {
            var productVariations = product.Variation ?? new List<ProductVariation>();
            cookieCart.Add(new CookieCartValue
            {
                ProductId = productId,
                Quantity = Math.Min(MaxItemQuantity, quantity),
                Variation = variation.Select(x => new CookieSelectedProductVariation
                {
                    Id = x.Key,
                    Value = x.Value,
                    Name = productVariations.FirstOrDefault(y => y.Id == x.Key)?.Name ?? string.Empty
                }).ToList()
            });
        }

        _cookieCartStorage.SaveCart(cookieCart);
    }

    public async Task UpdateCookieCartItemQuantityAsync(string cartId, int quantity)
    {
        if (quantity is <= 0 or > MaxItemQuantity)
        {
            _errorContainer.AddModelOnlyError($"Quantity must be between 1 and {MaxItemQuantity}.");
            return;
        }

        var cookieCart = _cookieCartStorage.GetCart();
        var cartVal = cookieCart.FirstOrDefault(x => x.Id == cartId);
        if (cartVal == null)
        {
            _errorContainer.AddModelOnlyError("Cart item doesnt exist");
            return;
        }

        var product = await _productRepository.GetByIdAsync(cartVal.ProductId);
        if (product == null)
        {
            _errorContainer.AddModelOnlyError("Product is no longer available.");
            return;
        }

        var selectedDict = (cartVal.Variation ?? new List<CookieSelectedProductVariation>())
            .Where(v => !string.IsNullOrWhiteSpace(v.Id) && !string.IsNullOrWhiteSpace(v.Value))
            .GroupBy(v => v.Id)
            .ToDictionary(g => g.Key, g => g.First().Value);

        var availableStock = ProductStockHelper.GetAvailableStock(product, selectedDict);
        if (quantity > availableStock)
        {
            _errorContainer.AddModelOnlyError(availableStock <= 0
                ? "This product option is currently out of stock."
                : $"Only {availableStock} item(s) available in stock.");
            return;
        }

        cartVal.Quantity = quantity;
        _cookieCartStorage.SaveCart(cookieCart);
    }

    public Task DeleteCookieCartItemAsync(string cartId)
    {
        var cookieCart = _cookieCartStorage.GetCart();
        var cartVal = cookieCart.FirstOrDefault(x => x.Id == cartId);
        if (cartVal == null)
        {
            _errorContainer.AddModelOnlyError("Cart item doesnt exist");
            return Task.CompletedTask;
        }

        cookieCart.Remove(cartVal);
        _cookieCartStorage.SaveCart(cookieCart);
        return Task.CompletedTask;
    }

    public async Task<List<AnonymShoppingCartListValueVM>> GetListFromCookieAsync()
    {
        var cookieCart = _cookieCartStorage.GetCart();
        if (cookieCart.Count == 0)
            return new List<AnonymShoppingCartListValueVM>();

        var products = await _productRepository.GetByIdsAsync(cookieCart.Select(y => y.ProductId));
        var result = new List<AnonymShoppingCartListValueVM>();

        foreach (var cookieVal in cookieCart)
        {
            var product = products.FirstOrDefault(p => p.Id == cookieVal.ProductId);
            if (product == null)
                continue;

            var cookieVars = cookieVal.Variation ?? new List<CookieSelectedProductVariation>();
            var selectedDict = cookieVars
                .Where(v => !string.IsNullOrWhiteSpace(v.Id) && !string.IsNullOrWhiteSpace(v.Value))
                .GroupBy(v => v.Id)
                .ToDictionary(g => g.Key, g => g.First().Value);

            result.Add(new AnonymShoppingCartListValueVM
            {
                Id = cookieVal.Id,
                ProductId = product.Id,
                ProductImage = product.Images.FirstOrDefault(),
                ProductName = product.Name,
                ProductPrice = product.Price,
                CompareAtPrice = product.CompareAtPrice,
                Quantity = Math.Clamp(cookieVal.Quantity, 1, MaxItemQuantity),
                AvailableStock = ProductStockHelper.GetAvailableStock(product, selectedDict),
                SelectedVariation = cookieVars.Select(x => x.ToVM()).ToList()
            });
        }

        return result;
    }

    public async Task AddOrUpdateAsync(ApplicationUser user, int productId, int quantity, Dictionary<string, string> variation)
    {
        variation = NormalizeVariation(variation);
        if (quantity is <= 0 or > MaxItemQuantity)
        {
            _errorContainer.AddModelOnlyError($"Quantity must be between 1 and {MaxItemQuantity}.");
            return;
        }

        var product = await _productRepository.GetByIdAsync(productId);
        if (product == null)
        {
            _errorContainer.AddModelOnlyError("Product not found");
            return;
        }

        if (!IsVariationValid(product, variation))
        {
            _errorContainer.AddModelOnlyError("Please select all variations");
            return;
        }

        var availableStock = ProductStockHelper.GetAvailableStock(product, variation);
        if (availableStock <= 0)
        {
            _errorContainer.AddModelOnlyError("This product option is currently out of stock.");
            return;
        }

        var userItems = await _shoppingCartItemRepository.GetListAsync(x => x.UserId == user.Id && x.ProductId == productId);
        var existingItem = userItems.FirstOrDefault(x =>
            (x.Variation ?? new List<SelectedProductVariation>())
                .Select(y => new KeyValuePair<string, string>(y.Id, y.Value))
                .OrderBy(y => y.Key)
                .SequenceEqual(variation.OrderBy(y => y.Key)));

        var targetQuantity = (existingItem?.Quantity ?? 0) + quantity;
        if (targetQuantity > availableStock)
        {
            _errorContainer.AddModelOnlyError($"Only {availableStock} item(s) available in stock.");
            return;
        }

        if (existingItem != null)
        {
            existingItem.Quantity = Math.Min(MaxItemQuantity, targetQuantity);
            _shoppingCartItemRepository.Update(existingItem);
        }
        else
        {
            var productVariations = product.Variation ?? new List<ProductVariation>();
            await _shoppingCartItemRepository.AddAsync(new ShoppingCartItem
            {
                ProductId = productId,
                Quantity = Math.Min(MaxItemQuantity, quantity),
                UserId = user.Id,
                Variation = variation.Select(x => new SelectedProductVariation
                {
                    Id = x.Key,
                    Name = productVariations.FirstOrDefault(y => y.Id == x.Key)?.Name ?? string.Empty,
                    Value = x.Value
                }).ToList()
            });
        }

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task UpdateCartItemQuantityAsync(ApplicationUser user, int cartId, int quantity)
    {
        if (quantity is <= 0 or > MaxItemQuantity)
        {
            _errorContainer.AddModelOnlyError($"Quantity must be between 1 and {MaxItemQuantity}.");
            return;
        }

        var cartVal = await _shoppingCartItemRepository.FirstOrDefaultAsync(x => x.UserId == user.Id && x.Id == cartId);
        if (cartVal == null)
        {
            _errorContainer.AddModelOnlyError("Cart item doesnt exist");
            return;
        }

        var product = await _productRepository.GetByIdAsync(cartVal.ProductId);
        if (product == null)
        {
            _errorContainer.AddModelOnlyError("Product is no longer available.");
            return;
        }

        var selectedDict = ProductStockHelper.ToSelectionDictionary(cartVal.Variation);
        var availableStock = ProductStockHelper.GetAvailableStock(product, selectedDict);
        if (quantity > availableStock)
        {
            _errorContainer.AddModelOnlyError(availableStock <= 0
                ? "This product option is currently out of stock."
                : $"Only {availableStock} item(s) available in stock.");
            return;
        }

        cartVal.Quantity = quantity;
        _shoppingCartItemRepository.Update(cartVal);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteCartItemAsync(ApplicationUser user, int id)
    {
        var cartVal = await _shoppingCartItemRepository.FirstOrDefaultAsync(x => x.UserId == user.Id && x.Id == id);
        if (cartVal == null)
        {
            _errorContainer.AddModelOnlyError("Cart item doesnt exist");
            return;
        }

        _shoppingCartItemRepository.Remove(cartVal);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task CookieCartConvertToDbCartAsync(ApplicationUser user)
    {
        var cookieCart = _cookieCartStorage.GetCart();
        if (cookieCart.Count == 0)
            return;

        try
        {
            var validCookieItems = cookieCart.Where(x => x.Quantity > 0 && x.ProductId > 0).ToList();
            if (validCookieItems.Count == 0)
                return;

            var products = await _productRepository.GetByIdsAsync(validCookieItems.Select(y => y.ProductId));
            var productMap = products.ToDictionary(p => p.Id);
            if (productMap.Count == 0)
                return;

            var cartItemList = await _shoppingCartItemRepository.GetByUserAndProductIdsAsync(
                user.Id,
                productMap.Keys);

            var newValues = new List<ShoppingCartItem>();

            foreach (var cookieCartItem in validCookieItems)
            {
                if (!productMap.TryGetValue(cookieCartItem.ProductId, out var product))
                    continue;

                var cookieVars = cookieCartItem.Variation ?? new List<CookieSelectedProductVariation>();
                var varDict = NormalizeVariation(
                    cookieVars
                        .GroupBy(v => v.Id)
                        .ToDictionary(g => g.Key, g => g.First().Value));

                if (!IsVariationValid(product, varDict))
                    continue;

                var availableStock = ProductStockHelper.GetAvailableStock(product, varDict);
                if (availableStock <= 0)
                    continue;

                var maxQty = Math.Min(MaxItemQuantity, availableStock);
                var clampedQty = Math.Clamp(cookieCartItem.Quantity, 1, maxQty);

                var existing = cartItemList.FirstOrDefault(x =>
                    cookieCartItem.ProductId == x.ProductId
                    && (x.Variation ?? new List<SelectedProductVariation>())
                        .Select(y => new KeyValuePair<string, string>(y.Id, y.Value))
                        .OrderBy(y => y.Key)
                        .SequenceEqual(varDict.OrderBy(y => y.Key)))
                    ?? newValues.FirstOrDefault(x =>
                        cookieCartItem.ProductId == x.ProductId
                        && x.Variation
                            .Select(y => new KeyValuePair<string, string>(y.Id, y.Value))
                            .OrderBy(y => y.Key)
                            .SequenceEqual(varDict.OrderBy(y => y.Key)));

                if (existing == null)
                {
                    var productVariations = product.Variation ?? new List<ProductVariation>();
                    newValues.Add(new ShoppingCartItem
                    {
                        ProductId = cookieCartItem.ProductId,
                        Quantity = clampedQty,
                        Variation = varDict.Select(kv => new SelectedProductVariation
                        {
                            Id = kv.Key,
                            Name = productVariations.FirstOrDefault(pv => pv.Id == kv.Key)?.Name ?? string.Empty,
                            Value = kv.Value
                        }).ToList(),
                        UserId = user.Id
                    });
                }
                else
                {
                    existing.Quantity = Math.Min(maxQty, existing.Quantity + clampedQty);
                    if (existing.Id > 0)
                        _shoppingCartItemRepository.Update(existing);
                }
            }

            if (newValues.Count > 0)
                await _shoppingCartItemRepository.AddRangeAsync(newValues);

            await _unitOfWork.SaveChangesAsync();
        }
        finally
        {
            _cookieCartStorage.ClearCart();
        }
    }

    public async Task<List<ShoppingCartItem>> GetListAsync(ApplicationUser user)
    {
        return await _shoppingCartItemRepository.GetByUserWithProductAsync(user.Id);
    }

    public async Task SetEmptyToCartAsync(string userId)
    {
        var items = await _shoppingCartItemRepository.GetListAsync(x => x.UserId == userId);
        if (items.Count > 0)
        {
            _shoppingCartItemRepository.RemoveRange(items);
            await _unitOfWork.SaveChangesAsync();
        }
    }

    private static Dictionary<string, string> NormalizeVariation(Dictionary<string, string>? variation)
    {
        if (variation == null || variation.Count == 0)
            return new Dictionary<string, string>();

        return variation
            .Where(x => !string.IsNullOrWhiteSpace(x.Key) && !string.IsNullOrWhiteSpace(x.Value))
            .ToDictionary(x => x.Key, x => x.Value);
    }

    private static bool IsVariationValid(Product product, Dictionary<string, string> variation)
    {
        var productVariations = (product.Variation ?? new List<ProductVariation>())
            .Where(x => !string.IsNullOrWhiteSpace(x.Id) && x.Value is { Count: > 0 })
            .ToList();

        if (productVariations.Count == 0)
            return variation.Count == 0;

        return productVariations.All(x => variation.ContainsKey(x.Id) && x.Value.Contains(variation[x.Id]))
            && variation.All(x => productVariations.Any(y => y.Id == x.Key && y.Value.Contains(x.Value)));
    }
}
