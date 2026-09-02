using System;

namespace LPDF.Core.Models;

/// <summary>
/// Defines cache item priorities for eviction policies
/// </summary>
public enum CacheItemPriority
{
    /// <summary>
    /// Low priority - items are evicted first
    /// </summary>
    Low,

    /// <summary>
    /// Normal priority - default behavior
    /// </summary>
    Normal,

    /// <summary>
    /// High priority - items are kept as long as possible
    /// </summary>
    High
}

/// <summary>
/// Represents a cached item with metadata
/// </summary>
/// <typeparam name="TKey">The type of the cache key</typeparam>
/// <typeparam name="TValue">The type of the cached value</typeparam>
public class CacheItem<TKey, TValue> where TKey : notnull
{
    /// <summary>
    /// Gets the cache key
    /// </summary>
    public TKey Key { get; }

    /// <summary>
    /// Gets the cached value
    /// </summary>
    public TValue Value { get; }

    /// <summary>
    /// Gets the priority of this cache item
    /// </summary>
    public CacheItemPriority Priority { get; set; }

    /// <summary>
    /// Gets the timestamp when this item was last accessed
    /// </summary>
    public DateTime LastAccessTime { get; private set; }

    /// <summary>
    /// Gets the timestamp when this item was created
    /// </summary>
    public DateTime CreationTime { get; }

    /// <summary>
    /// Gets the number of times this item has been accessed
    /// </summary>
    public int AccessCount { get; private set; }

    /// <summary>
    /// Gets or sets the size of this item in bytes (for memory-based eviction)
    /// </summary>
    public long Size { get; set; }

    /// <summary>
    /// Initializes a new instance of the CacheItem class
    /// </summary>
    /// <param name="key">The cache key</param>
    /// <param name="value">The cached value</param>
    /// <param name="priority">The priority of the item</param>
    public CacheItem(TKey key, TValue value, CacheItemPriority priority = CacheItemPriority.Normal)
    {
        Key = key;
        Value = value;
        Priority = priority;
        CreationTime = DateTime.UtcNow;
        LastAccessTime = DateTime.UtcNow;
        AccessCount = 0;
        Size = 0;
    }

    /// <summary>
    /// Records an access to this cache item
    /// </summary>
    public void RecordAccess()
    {
        LastAccessTime = DateTime.UtcNow;
        AccessCount++;
    }
}

/// <summary>
/// Cache policy configuration for page rendering and other cached resources
/// </summary>
public class CachePolicy
{
    /// <summary>
    /// Gets or sets the maximum number of items to keep in cache
    /// </summary>
    public int MaxItems { get; set; } = 20;

    /// <summary>
    /// Gets or sets the maximum memory size in bytes (0 = unlimited)
    /// </summary>
    public long MaxMemoryBytes { get; set; } = 100 * 1024 * 1024; // 100MB default

    /// <summary>
    /// Gets or sets the time after which an unused item is expired
    /// </summary>
    public TimeSpan SlidingExpiration { get; set; } = TimeSpan.FromMinutes(5);

    /// <summary>
    /// Gets or sets the absolute time after which an item is expired
    /// </summary>
    public TimeSpan? AbsoluteExpiration { get; set; }

    /// <summary>
    /// Gets or sets whether to use Least Recently Used (LRU) eviction policy
    /// </summary>
    public bool UseLRUPolicy { get; set; } = true;

    /// <summary>
    /// Gets or sets whether to pre-render adjacent pages
    /// </summary>
    public bool PreRenderAdjacentPages { get; set; } = true;

    /// <summary>
    /// Gets or sets the number of adjacent pages to pre-render
    /// </summary>
    public int PreRenderCount { get; set; } = 2;

    /// <summary>
    /// Gets or sets whether to cache page bitmaps at multiple zoom levels
    /// </summary>
    public bool CacheMultipleZoomLevels { get; set; } = false;

    /// <summary>
    /// Creates a default cache policy optimized for page rendering
    /// </summary>
    /// <returns>A cache policy with default page rendering settings</returns>
    public static CachePolicy CreateDefaultForPageRendering()
    {
        return new CachePolicy
        {
            MaxItems = 20,
            MaxMemoryBytes = 200 * 1024 * 1024, // 200MB for page cache
            SlidingExpiration = TimeSpan.FromMinutes(10),
            UseLRUPolicy = true,
            PreRenderAdjacentPages = true,
            PreRenderCount = 2
        };
    }

    /// <summary>
    /// Creates a memory-constrained cache policy
    /// </summary>
    /// <param name="maxMemoryMB">Maximum memory in megabytes</param>
    /// <returns>A cache policy with memory constraints</returns>
    public static CachePolicy CreateMemoryConstrained(int maxMemoryMB)
    {
        return new CachePolicy
        {
            MaxItems = 10,
            MaxMemoryBytes = maxMemoryMB * 1024 * 1024,
            SlidingExpiration = TimeSpan.FromMinutes(3),
            UseLRUPolicy = true,
            PreRenderAdjacentPages = false
        };
    }
}
