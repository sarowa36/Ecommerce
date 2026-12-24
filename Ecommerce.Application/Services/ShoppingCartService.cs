using Ecommerce.Application.Abstractions.Persistence;
using Ecommerce.Application.Abstractions.Persistence.Repositories;
using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Models;
using Ecommerce.Application.Common.Results;
using Ecommerce.Application.Mappings;
using Ecommerce.Application.ViewModels.ShoppingCart;
using Ecommerce.Domain.Entities;
using Ecommerce.Domain.ValueObjects;

namespace Ecommerce.Application.Services;

public class ShoppingCartService : IShoppingCartService
{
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

        if (quantity <= 0)
        {
            _errorContainer.AddModelOnlyError("Quantity Must Be Greater Than 0");
            return;
        }

        var cookieCart = _cookieCartStorage.GetCart();
        var existingItem = cookieCart.FirstOrDefault(x =>
            x.ProductId == productId
            && (x.Variation ?? new List<CookieSelectedProductVariation>())
                .Select(y => new KeyValuePair<string, string>(y.Id, y.Value))
                .OrderBy(y => y.Key)
                .SequenceEqual(variation.OrderBy(y => y.Key)));

        if (existingItem != null)
        {
            existingItem.Quantity += quantity;
        }
        else
        {
            var productVariations = product.Variation ?? new List<ProductVariation>();
            cookieCart.Add(new CookieCartValue
            {
                ProductId = productId,
                Quantity = quantity,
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

    public Task UpdateCookieCartItemQuantityAsync(string cartId, int quantity)
    {
        if (quantity <= 0)
        {
            _errorContainer.AddModelOnlyError("Quantity is unacceptable");
            return Task.CompletedTask;
        }

        var cookieCart = _cookieCartStorage.GetCart();
        var cartVal = cookieCart.FirstOrDefault(x => x.Id == cartId);
        if (cartVal == null)
        {
            _errorContainer.AddModelOnlyError("Cart item doesnt exist");
            return Task.CompletedTask;
        }

        cartVal.Quantity = quantity;
        _cookieCartStorage.SaveCart(cookieCart);
        return Task.CompletedTask;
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

            result.Add(new AnonymShoppingCartListValueVM
            {
                Id = cookieVal.Id,
                ProductId = product.Id,
                ProductImage = product.Images.FirstOrDefault(),
                ProductName = product.Name,
                ProductPrice = product.Price,
                Quantity = cookieVal.Quantity,
                SelectedVariation = cookieVal.Variation.Select(x => x.ToVM()).ToList()
            });
        }

        return result;
    }

    public async Task AddOrUpdateAsync(ApplicationUser user, int productId, int quantity, Dictionary<string, string> variation)
    {
        variation = NormalizeVariation(variation);
        if (quantity <= 0)
        {
            _errorContainer.AddModelOnlyError("Quantity Must Be Greater Than 0");
            return;
        }

        var userItems = await _shoppingCartItemRepository.GetListAsync(x => x.UserId == user.Id && x.ProductId == productId);
        var existingItem = userItems.FirstOrDefault(x =>
            (x.Variation ?? new List<SelectedProductVariation>())
                .Select(y => new KeyValuePair<string, string>(y.Id, y.Value))
                .OrderBy(y => y.Key)
                .SequenceEqual(variation.OrderBy(y => y.Key)));

        if (existingItem != null)
        {
            existingItem.Quantity = quantity;
            _shoppingCartItemRepository.Update(existingItem);
        }
        else
        {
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

            var productVariations = product.Variation ?? new List<ProductVariation>();
            await _shoppingCartItemRepository.AddAsync(new ShoppingCartItem
            {
                ProductId = productId,
                Quantity = quantity,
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
        if (quantity <= 0)
        {
            _errorContainer.AddModelOnlyError("Quantity is unacceptable");
            return;
        }

        var cartVal = await _shoppingCartItemRepository.FirstOrDefaultAsync(x => x.UserId == user.Id && x.Id == cartId);
        if (cartVal == null)
        {
            _errorContainer.AddModelOnlyError("Cart item doesnt exist");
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

        if (cookieCart.All(x => x.Quantity > 0))
        {
            var cartItemList = await _shoppingCartItemRepository.GetByUserAndProductIdsAsync(
                user.Id,
                cookieCart.Select(y => y.ProductId));

            var newValues = new List<ShoppingCartItem>();
            foreach (var cookieCartItem in cookieCart)
            {
                var existing = cartItemList.FirstOrDefault(x =>
                    cookieCartItem.ProductId == x.ProductId
                    && x.Variation
                        .Select(y => new KeyValuePair<string, string>(y.Id, y.Value))
                        .OrderBy(y => y.Key)
                        .SequenceEqual(cookieCartItem.Variation
                            .Select(y => new KeyValuePair<string, string>(y.Id, y.Value))
                            .OrderBy(y => y.Key)));

                if (existing == null)
                {
                    newValues.Add(new ShoppingCartItem
                    {
                        ProductId = cookieCartItem.ProductId,
                        Quantity = cookieCartItem.Quantity,
                        Variation = cookieCartItem.Variation.Select(x => x.ToDomain()).ToList(),
                        UserId = user.Id
                    });
                }
                else
                {
                    existing.Quantity = cookieCartItem.Quantity;
                    _shoppingCartItemRepository.Update(existing);
                }
            }

            if (newValues.Count > 0)
                await _shoppingCartItemRepository.AddRangeAsync(newValues);

            await _unitOfWork.SaveChangesAsync();
        }

        _cookieCartStorage.ClearCart();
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
