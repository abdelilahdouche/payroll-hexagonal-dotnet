namespace SmartNova.Infrastructure.Persistence;

/// <summary>Child rows saved with their parent get their id from the domain.</summary>
internal static class ChildSync
{
    public static void Sync<TEntity>(
        DbContext context,
        ICollection<TEntity> existing,
        IEnumerable<TEntity> incoming,
        Func<TEntity, Guid> id
    )
        where TEntity : class
    {
        var wanted = incoming.ToList();
        foreach (var old in existing.ToList().Where(e => wanted.All(w => id(w) != id(e))))
        {
            existing.Remove(old);
            context.Remove(old);
        }

        foreach (var item in wanted)
        {
            var current = existing.FirstOrDefault(e => id(e) == id(item));
            if (current is null)
            {
                existing.Add(item);
                context.Entry(item).State = EntityState.Added;
            }
            else
            {
                context.Entry(current).CurrentValues.SetValues(item);
            }
        }
    }
}
