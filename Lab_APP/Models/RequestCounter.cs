namespace Lab_APP.Models;

using System.Collections.Concurrent;

public class RequestCounter
{
    private readonly ConcurrentDictionary<string, long> _counts = new();

    public void Increment(string path)
    {
        _counts.AddOrUpdate(
            path,
            1,
            (_, current) => current + 1
        );
    }

    public IEnumerable<KeyValuePair<string, long>> GetTop(int count)
    {
        return _counts
            .OrderByDescending(x => x.Value)
            .Take(count)
            .ToList();
    }
}