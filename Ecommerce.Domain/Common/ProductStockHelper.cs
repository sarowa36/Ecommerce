using Ecommerce.Domain.Entities;
using Ecommerce.Domain.ValueObjects;

namespace Ecommerce.Domain.Common;

public static class ProductStockHelper
{
    public static string BuildKey(IReadOnlyDictionary<string, string>? selections)
    {
        if (selections == null || selections.Count == 0)
            return string.Empty;

        return string.Join(
            "|",
            selections
                .Where(kv => !string.IsNullOrWhiteSpace(kv.Key) && !string.IsNullOrWhiteSpace(kv.Value))
                .OrderBy(kv => kv.Key.Trim(), StringComparer.Ordinal)
                .Select(kv => $"{kv.Key.Trim()}:{kv.Value.Trim()}"));
    }

    public static Dictionary<string, string> ToSelectionDictionary(IEnumerable<SelectedProductVariation>? variations)
    {
        if (variations == null)
            return new Dictionary<string, string>();

        return variations
            .Where(v => !string.IsNullOrWhiteSpace(v.Id) && !string.IsNullOrWhiteSpace(v.Value))
            .GroupBy(v => v.Id.Trim(), StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.First().Value.Trim(), StringComparer.Ordinal);
    }

    public static void NormalizeInventory(Product product)
    {
        var cleanedVariations = (product.Variation ?? new List<ProductVariation>())
            .Where(v => !string.IsNullOrWhiteSpace(v.Name) && v.Value != null)
            .Select(v => new ProductVariation
            {
                Id = string.IsNullOrWhiteSpace(v.Id) ? Guid.NewGuid().ToString() : v.Id.Trim(),
                Name = v.Name.Trim(),
                Value = v.Value
                    .Where(opt => !string.IsNullOrWhiteSpace(opt))
                    .Select(opt => opt.Trim())
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList()
            })
            .Where(v => v.Value.Count > 0)
            .ToList();

        if (cleanedVariations.Count == 0)
        {
            product.Variation = new List<ProductVariation>();
            product.VariantStocks = null;
            product.Stock = Math.Max(0, product.Stock);
            return;
        }

        product.Variation = cleanedVariations;
        var combinations = BuildCombinations(cleanedVariations);
        var incoming = product.VariantStocks ?? new List<ProductVariantStock>();

        if (incoming.Count == 0)
        {
            var total = Math.Max(0, product.Stock);
            var perCombo = combinations.Count > 0 ? total / combinations.Count : 0;
            var remainder = combinations.Count > 0 ? total % combinations.Count : 0;

            product.VariantStocks = combinations
                .Select((combo, idx) => new ProductVariantStock
                {
                    Key = BuildKey(combo),
                    Selections = combo,
                    Stock = perCombo + (idx < remainder ? 1 : 0)
                })
                .ToList();
            product.Stock = product.VariantStocks.Sum(v => v.Stock);
            return;
        }

        var normalizedList = new List<ProductVariantStock>(combinations.Count);
        foreach (var combo in combinations)
        {
            var key = BuildKey(combo);
            var match = FindIncomingMatch(incoming, cleanedVariations, combo, key);
            normalizedList.Add(new ProductVariantStock
            {
                Key = key,
                Selections = combo,
                Stock = Math.Max(0, match?.Stock ?? 0)
            });
        }

        product.VariantStocks = normalizedList;
        product.Stock = normalizedList.Sum(v => v.Stock);
    }

    public static int GetAvailableStock(Product product, IReadOnlyDictionary<string, string>? selectedVariation = null)
    {
        var activeVariations = GetActiveVariations(product);
        if (activeVariations.Count == 0 || product.VariantStocks is not { Count: > 0 })
            return Math.Max(0, product.Stock);

        if (selectedVariation == null || selectedVariation.Count == 0)
            return Math.Max(0, product.Stock);

        var key = BuildKey(selectedVariation);
        var match = product.VariantStocks.FirstOrDefault(v =>
            string.Equals(v.Key, key, StringComparison.Ordinal)
            || string.Equals(BuildKey(v.Selections), key, StringComparison.Ordinal));

        return match != null ? Math.Max(0, match.Stock) : 0;
    }

    public static bool TryDeductStock(
        Product product,
        IEnumerable<SelectedProductVariation>? selectedVariation,
        int quantity)
    {
        if (quantity <= 0)
            return true;

        var activeVariations = GetActiveVariations(product);
        if (activeVariations.Count > 0 && product.VariantStocks is { Count: > 0 })
        {
            var match = FindVariantEntry(product, activeVariations, selectedVariation);
            if (match == null || match.Stock < quantity)
                return false;

            product.VariantStocks = product.VariantStocks
                .Select(v => ReferenceEquals(v, match)
                    ? new ProductVariantStock
                    {
                        Key = v.Key,
                        Selections = new Dictionary<string, string>(v.Selections),
                        Stock = Math.Max(0, v.Stock - quantity)
                    }
                    : v)
                .ToList();

            product.Stock = product.VariantStocks.Sum(v => Math.Max(0, v.Stock));
            return true;
        }

        if (product.Stock < quantity)
            return false;

        product.Stock -= quantity;
        return true;
    }

    public static void RestoreStock(
        Product product,
        IEnumerable<SelectedProductVariation>? selectedVariation,
        int quantity)
    {
        if (quantity <= 0)
            return;

        var activeVariations = GetActiveVariations(product);
        if (activeVariations.Count > 0 && product.VariantStocks is { Count: > 0 })
        {
            var match = FindVariantEntry(product, activeVariations, selectedVariation);
            if (match != null)
            {
                product.VariantStocks = product.VariantStocks
                    .Select(v => ReferenceEquals(v, match)
                        ? new ProductVariantStock
                        {
                            Key = v.Key,
                            Selections = new Dictionary<string, string>(v.Selections),
                            Stock = Math.Max(0, v.Stock) + quantity
                        }
                        : v)
                    .ToList();

                product.Stock = product.VariantStocks.Sum(v => Math.Max(0, v.Stock));
                return;
            }
        }

        product.Stock = Math.Max(0, product.Stock) + quantity;
    }

    private static List<ProductVariation> GetActiveVariations(Product product) =>
        (product.Variation ?? new List<ProductVariation>())
            .Where(v => !string.IsNullOrWhiteSpace(v.Id) && v.Value is { Count: > 0 })
            .ToList();

    private static List<Dictionary<string, string>> BuildCombinations(List<ProductVariation> variations)
    {
        var results = new List<Dictionary<string, string>> { new(StringComparer.Ordinal) };
        foreach (var variation in variations)
        {
            var next = new List<Dictionary<string, string>>();
            foreach (var prefix in results)
            {
                foreach (var option in variation.Value)
                {
                    var copy = new Dictionary<string, string>(prefix, StringComparer.Ordinal)
                    {
                        [variation.Id] = option
                    };
                    next.Add(copy);
                }
            }
            results = next;
        }
        return results;
    }

    private static ProductVariantStock? FindIncomingMatch(
        List<ProductVariantStock> incoming,
        List<ProductVariation> variations,
        Dictionary<string, string> combo,
        string canonicalKey)
    {
        var direct = incoming.FirstOrDefault(v =>
            string.Equals(v.Key, canonicalKey, StringComparison.Ordinal)
            || string.Equals(BuildKey(v.Selections), canonicalKey, StringComparison.Ordinal));

        if (direct != null)
            return direct;

        // Fallback match by variation Name -> OptionValue or ordered option tuple when newly created variations got fresh server IDs.
        var comboByName = variations.ToDictionary(
            v => v.Name,
            v => combo[v.Id],
            StringComparer.OrdinalIgnoreCase);

        return incoming.FirstOrDefault(v =>
            v.Selections != null
            && v.Selections.Count == comboByName.Count
            && comboByName.All(kv =>
                (v.Selections.TryGetValue(kv.Key, out var byName) && string.Equals(byName?.Trim(), kv.Value, StringComparison.OrdinalIgnoreCase))
                || v.Selections.Values.Count(val => string.Equals(val?.Trim(), kv.Value, StringComparison.OrdinalIgnoreCase)) > 0
                   && comboByName.Values.OrderBy(x => x, StringComparer.OrdinalIgnoreCase)
                       .SequenceEqual(v.Selections.Values.Select(x => x?.Trim() ?? string.Empty).OrderBy(x => x, StringComparer.OrdinalIgnoreCase), StringComparer.OrdinalIgnoreCase)));
    }

    private static ProductVariantStock? FindVariantEntry(
        Product product,
        List<ProductVariation> activeVariations,
        IEnumerable<SelectedProductVariation>? selectedVariation)
    {
        var list = selectedVariation?.ToList() ?? new List<SelectedProductVariation>();
        var dict = ToSelectionDictionary(list);
        var key = BuildKey(dict);

        var exact = product.VariantStocks!.FirstOrDefault(v =>
            string.Equals(v.Key, key, StringComparison.Ordinal)
            || string.Equals(BuildKey(v.Selections), key, StringComparison.Ordinal));

        if (exact != null)
            return exact;

        if (list.Count == activeVariations.Count)
        {
            var mappedByName = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var pv in activeVariations)
            {
                var found = list.FirstOrDefault(sv =>
                    string.Equals(sv.Name?.Trim(), pv.Name?.Trim(), StringComparison.OrdinalIgnoreCase));
                if (found != null)
                    mappedByName[pv.Id] = found.Value.Trim();
            }

            if (mappedByName.Count == activeVariations.Count)
            {
                var fallbackKey = BuildKey(mappedByName);
                return product.VariantStocks!.FirstOrDefault(v =>
                    string.Equals(v.Key, fallbackKey, StringComparison.Ordinal)
                    || string.Equals(BuildKey(v.Selections), fallbackKey, StringComparison.Ordinal));
            }
        }

        return null;
    }
}
