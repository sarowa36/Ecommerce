using Ecommerce.Domain.Common;

namespace Ecommerce.Application.Common.Helpers;

public static class RecursiveHelpers
{
    /// <summary>
    /// Converts a recursive list to a flat list starting from child to parent, with cycle protection.
    /// </summary>
    public static List<T> RecursiveListToDefaultListChildToParent<T>(int id, List<T> allItems, HashSet<int>? visited = null)
        where T : class, IIntIdentity, IRecursive<T>
    {
        visited ??= new HashSet<int>();
        var result = new List<T>();
        if (!visited.Add(id))
            return result;

        var current = allItems.FirstOrDefault(x => x.Id == id);
        if (current != null)
        {
            result.Add(current);
            if (current.ParentId != null && !visited.Contains(current.ParentId.Value))
            {
                result.AddRange(RecursiveListToDefaultListChildToParent(current.ParentId.Value, allItems, visited));
            }
        }
        return result;
    }

    /// <summary>
    /// Converts a recursive tree to a flat list starting from parent to children, with cycle protection.
    /// </summary>
    public static List<T> RecursiveListToDefaultListParentToChild<T>(this IEnumerable<T> list, HashSet<int>? visited = null)
        where T : class, IIntIdentity, IRecursive<T>
    {
        visited ??= new HashSet<int>();
        var result = new List<T>();
        foreach (var item in list)
        {
            if (!visited.Add(item.Id))
                continue;

            result.Add(item);
            if (item.Childrens is { Count: > 0 })
            {
                result.AddRange(item.Childrens.RecursiveListToDefaultListParentToChild(visited));
            }
        }
        return result;
    }

    /// <summary>
    /// Recursively locates an item by id and removes it (and its subtree) from the tree, with cycle protection.
    /// </summary>
    public static List<T> FindRecursiveValueAndRemoveFromList<T>(this List<T> list, int id, HashSet<int>? visited = null)
        where T : class, IIntIdentity, IRecursive<T>
    {
        visited ??= new HashSet<int>();
        for (int i = 0; i < list.Count; i++)
        {
            var item = list[i];
            if (item.Id == id)
            {
                list.RemoveAt(i);
                break;
            }
            if (visited.Add(item.Id) && item.Childrens is { Count: > 0 })
            {
                item.Childrens = item.Childrens.FindRecursiveValueAndRemoveFromList(id, visited);
            }
        }
        return list;
    }
}
