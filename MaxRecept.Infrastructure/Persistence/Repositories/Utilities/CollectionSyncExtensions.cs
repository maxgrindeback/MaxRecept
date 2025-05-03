namespace MaxRecept.Infrastructure.Persistence.Repositories.Utilities;

public static class CollectionSyncExtensions
{
    public static void Sync<T, TKey>(
        this ICollection<T> existing,
        IEnumerable<T> updated,
        Func<T, TKey> keySelector,
        Action<T, T> updateAction)
        where T : class
    {
        var updatedList = updated.ToList();

        // Remove missing
        foreach (var item in existing.ToList())
        {
            if (!updatedList.Any(u => EqualityComparer<TKey>.Default.Equals(keySelector(u), keySelector(item))))
                existing.Remove(item);
        }

        // Add new and update existing
        foreach (var updatedItem in updatedList)
        {
            //var existingItem = existing.FirstOrDefault(e => EqualityComparer<TKey>.Default.Equals(keySelector(e), keySelector(updatedItem)));
            //if (existingItem != null)
            //{
            //    // Update
            //    updateAction(existingItem, updatedItem);
            //}
            //else
            //{
            //    // Add new
            //    existing.Add(updatedItem);
            //}
            bool isNew = EqualityComparer<TKey>.Default.Equals(keySelector(updatedItem), default);

            if (isNew)
            {
                // New item, just add it
                existing.Add(updatedItem);
            }
            else
            {
                var existingItem = existing.FirstOrDefault(e => EqualityComparer<TKey>.Default.Equals(keySelector(e), keySelector(updatedItem)));
                if (existingItem != null)
                {
                    // Update
                    updateAction(existingItem, updatedItem);
                }
                else
                {
                    // No existing found → add
                    existing.Add(updatedItem);
                }
            }
        }
    }
}