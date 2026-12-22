using Ecommerce.Domain.Common;

namespace Ecommerce.Application.Common.Helpers;

public static class RecursiveHelpers
{
    /// <summary>
    /// Converts a recursive list to a flat list starting from child to parent.
    /// </summary>
    public static List<T> RecursiveListToDefaultListChildToParent<T>(int id, List<T> allItems)
        where T : class, IIntIdentity, IRecursive<T>
    {
        var result = new List<T>();
        var current = allItems.FirstOrDefault(x => x.Id == id);
        if (current != null)
        {
            result.Add(current);
            if (current.ParentId != null)
            {
                result.AddRange(RecursiveListToDefaultListChildToParent(current.ParentId.Value, allItems));
            }
        }
        return result;
    }

    /// <summary>
    /// Converts a recursive tree to a flat list starting from parent to children.
    /// </summary>
    public static List<T> RecursiveListToDefaultListParentToChild<T>(this IEnumerable<T> list)
        where T : class, IIntIdentity, IRecursive<T>
    {
        var result = new List<T>();
        foreach (var item in list)
        {
            result.Add(item);
            if (item.Childrens is { Count: > 0 })
            {
                result.AddRange(item.Childrens.RecursiveListToDefaultListParentToChild());
            }
        }
        return result;
    }

    /// <summary>
    /// Recursively locates an item by id and removes it from the tree.
    /// </summary>
    public static List<T> FindRecursiveValueAndRemoveFromList<T>(this List<T> list, int id)
        where T : class, IIntIdentity, IRecursive<T>
    {
        for (int i = 0; i < list.Count; i++)
        {
            var item = list[i];
            if (item.Id == id)
            {
                list.RemoveAt(i);
                break;
            }
            if (item.Childrens is { Count: > 0 })
            {
                item.Childrens = item.Childrens.FindRecursiveValueAndRemoveFromList(id);
            }
        }
        return list;
    }
}
