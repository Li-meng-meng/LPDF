using LPDF.Core.Models;
using System.Drawing;

namespace LPDF.Cache;

/// <summary>
/// Memory-based cache for rendered PDF pages with configurable eviction policies
/// </summary>
public class PageRenderCache : IDisposable
{
    private readonly Dictionary<PageCacheKey, CacheItem<PageCacheKey, Bitmap>> _cache;
    private readonly CachePolicy _policy;
    private readonly object _lock;
    private long _currentMemoryUsage;
    private bool _disposed;

    /// <summary>
    /// Gets the number of items currently in the cache
    /// </summary>
    public int Count => _cache.Count;

    /// <summary>
    /// Gets the current memory usage in bytes
    /// </summary>
    public long CurrentMemoryUsage => _currentMemoryUsage;

    /// <summary>
    /// Event raised when an item is evicted from the cache
    /// </summary>
    public event EventHandler<CacheEvictionEventArgs>? ItemEvicted;

    /// <summary>
    /// Event raised when cache statistics change
    /// </summary>
    public event EventHandler<CacheStatisticsEventArgs>? StatisticsChanged;

    /// <summary>
    /// Initializes a new instance of the PageRenderCache class
    /// </summary>
    /// <param name="policy">The cache policy to use</param>
    public PageRenderCache(CachePolicy? policy = null)
    {
        _cache = new Dictionary<PageCacheKey, CacheItem<PageCacheKey, Bitmap>>();
        _policy = policy ?? CachePolicy.CreateDefaultForPageRendering();
        _lock = new object();
        _currentMemoryUsage = 0;
    }

    /// <summary>
    /// Gets a cached page render if available
    /// </summary>
    /// <param name="documentId">The document identifier</param>
    /// <param name="pageIndex">The page index</param>
    /// <param name="zoom">The zoom level</param>
    /// <returns>The cached bitmap, or null if not found</returns>
    public Bitmap? Get(string documentId, int pageIndex, double zoom)
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(PageRenderCache));

        var key = new PageCacheKey(documentId, pageIndex, zoom);

        lock (_lock)
        {
            if (_cache.TryGetValue(key, out var cacheItem))
            {
                if (!IsExpired(cacheItem))
                {
                    cacheItem.RecordAccess();
                    return cacheItem.Value;
                }
                else
                {
                    // Remove expired item
                    RemoveItem(key);
                }
            }
        }

        return null;
    }

    /// <summary>
    /// Adds or updates a cached page render
    /// </summary>
    /// <param name="documentId">The document identifier</param>
    /// <param name="pageIndex">The page index</param>
    /// <param name="zoom">The zoom level</param>
    /// <param name="bitmap">The rendered bitmap</param>
    /// <param name="priority">The cache priority</param>
    public void AddOrUpdate(string documentId, int pageIndex, double zoom, Bitmap bitmap, CacheItemPriority priority = CacheItemPriority.Normal)
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(PageRenderCache));

        if (bitmap == null)
            throw new ArgumentNullException(nameof(bitmap));

        var key = new PageCacheKey(documentId, pageIndex, zoom);

        lock (_lock)
        {
            // Calculate bitmap size
            long bitmapSize = EstimateBitmapSize(bitmap);

            // Check if we need to evict items
            EnsureCapacity(bitmapSize);

            // Create cache item
            var cacheItem = new CacheItem<PageCacheKey, Bitmap>(key, bitmap, priority);
            cacheItem.Size = bitmapSize;

            // Add or update
            if (_cache.ContainsKey(key))
            {
                // Remove old item to update memory usage
                RemoveItem(key);
            }

            _cache[key] = cacheItem;
            _currentMemoryUsage += bitmapSize;

            OnStatisticsChanged();
        }
    }

    /// <summary>
    /// Removes a specific item from the cache
    /// </summary>
    /// <param name="documentId">The document identifier</param>
    /// <param name="pageIndex">The page index</param>
    /// <param name="zoom">The zoom level</param>
    /// <returns>True if the item was found and removed</returns>
    public bool Remove(string documentId, int pageIndex, double zoom)
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(PageRenderCache));

        var key = new PageCacheKey(documentId, pageIndex, zoom);

        lock (_lock)
        {
            return RemoveItem(key);
        }
    }

    /// <summary>
    /// Removes all cached pages for a specific document
    /// </summary>
    /// <param name="documentId">The document identifier</param>
    /// <returns>The number of items removed</returns>
    public int RemoveDocument(string documentId)
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(PageRenderCache));

        lock (_lock)
        {
            var keysToRemove = _cache.Keys
                .Where(key => key.DocumentId == documentId)
                .ToList();

            foreach (var key in keysToRemove)
            {
                RemoveItem(key);
            }

            return keysToRemove.Count;
        }
    }

    /// <summary>
    /// Clears all items from the cache
    /// </summary>
    public void Clear()
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(PageRenderCache));

        lock (_lock)
        {
            foreach (var item in _cache.Values)
            {
                item.Value?.Dispose();
            }

            _cache.Clear();
            _currentMemoryUsage = 0;

            OnStatisticsChanged();
        }
    }

    /// <summary>
    /// Gets cache statistics
    /// </summary>
    /// <returns>Current cache statistics</returns>
    public CacheStatistics GetStatistics()
    {
        lock (_lock)
        {
            return new CacheStatistics
            {
                ItemCount = _cache.Count,
                MemoryUsageBytes = _currentMemoryUsage,
                MemoryLimitBytes = _policy.MaxMemoryBytes,
                HitRatio = CalculateHitRatio(),
                MostRecentAccess = _cache.Values.Max(item => item.LastAccessTime)
            };
        }
    }

    /// <summary>
    /// Removes an item from the cache
    /// </summary>
    private bool RemoveItem(PageCacheKey key)
    {
        if (_cache.TryGetValue(key, out var item))
        {
            _currentMemoryUsage -= item.Size;
            item.Value?.Dispose();
            _cache.Remove(key);
            return true;
        }
        return false;
    }

    /// <summary>
    /// Ensures cache has capacity for a new item by evicting items if necessary
    /// </summary>
    private void EnsureCapacity(long requiredSize)
    {
        // Check item count limit
        while (_cache.Count >= _policy.MaxItems)
        {
            EvictOneItem();
        }

        // Check memory limit
        while (_currentMemoryUsage + requiredSize > _policy.MaxMemoryBytes && _cache.Count > 0)
        {
            EvictOneItem();
        }
    }

    /// <summary>
    /// Evicts a single item based on the configured policy
    /// </summary>
    private void EvictOneItem()
    {
        if (_cache.Count == 0)
            return;

        PageCacheKey keyToEvict;
        if (_policy.UseLRUPolicy)
        {
            // LRU: Evict least recently used item
            keyToEvict = _cache.OrderBy(kvp => kvp.Value.LastAccessTime).First().Key;
        }
        else
        {
            // Evict lowest priority item, then by access time
            keyToEvict = _cache
                .OrderBy(kvp => kvp.Value.Priority)
                .ThenBy(kvp => kvp.Value.LastAccessTime)
                .First().Key;
        }

        var evictedItem = _cache[keyToEvict];
        RemoveItem(keyToEvict);

        OnItemEvicted(new CacheEvictionEventArgs(
            keyToEvict.DocumentId,
            keyToEvict.PageIndex,
            evictedItem.Priority));
    }

    /// <summary>
    /// Checks if a cache item has expired
    /// </summary>
    private bool IsExpired(CacheItem<PageCacheKey, Bitmap> item)
    {
        var now = DateTime.UtcNow;

        // Check sliding expiration
        if ((now - item.LastAccessTime) > _policy.SlidingExpiration)
            return true;

        // Check absolute expiration
        if (_policy.AbsoluteExpiration.HasValue &&
            (now - item.CreationTime) > _policy.AbsoluteExpiration.Value)
            return true;

        return false;
    }

    /// <summary>
    /// Estimates the memory size of a bitmap
    /// </summary>
    private long EstimateBitmapSize(Bitmap bitmap)
    {
        // Rough estimate: width * height * 4 bytes (32-bit RGBA)
        return (long)bitmap.Width * bitmap.Height * 4L;
    }

    /// <summary>
    /// Calculates the cache hit ratio (placeholder - would need actual tracking)
    /// </summary>
    private double CalculateHitRatio()
    {
        // TODO: Implement actual hit/miss tracking
        return 0.0;
    }

    /// <summary>
    /// Raises the ItemEvicted event
    /// </summary>
    protected virtual void OnItemEvicted(CacheEvictionEventArgs e)
    {
        ItemEvicted?.Invoke(this, e);
    }

    /// <summary>
    /// Raises the StatisticsChanged event
    /// </summary>
    protected virtual void OnStatisticsChanged()
    {
        StatisticsChanged?.Invoke(this, new CacheStatisticsEventArgs(GetStatistics()));
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_disposed)
            return;

        Clear();
        _disposed = true;
        GC.SuppressFinalize(this);
    }
}

/// <summary>
/// Cache key for rendered pages
/// </summary>
public record PageCacheKey(string DocumentId, int PageIndex, double Zoom);

/// <summary>
/// Cache statistics information
/// </summary>
public class CacheStatistics
{
    /// <summary>
    /// Gets or sets the number of items in the cache
    /// </summary>
    public int ItemCount { get; set; }

    /// <summary>
    /// Gets or sets the current memory usage in bytes
    /// </summary>
    public long MemoryUsageBytes { get; set; }

    /// <summary>
    /// Gets or sets the memory limit in bytes
    /// </summary>
    public long MemoryLimitBytes { get; set; }

    /// <summary>
    /// Gets or sets the cache hit ratio (0.0 to 1.0)
    /// </summary>
    public double HitRatio { get; set; }

    /// <summary>
    /// Gets or sets the most recent access time
    /// </summary>
    public DateTime MostRecentAccess { get; set; }

    /// <summary>
    /// Gets the memory usage as a percentage of the limit
    /// </summary>
    public double MemoryUsagePercent =>
        MemoryLimitBytes > 0 ? (MemoryUsageBytes * 100.0 / MemoryLimitBytes) : 0;
}

/// <summary>
/// Event arguments for cache eviction
/// </summary>
public class CacheEvictionEventArgs : EventArgs
{
    /// <summary>
    /// Gets the document ID of the evicted item
    /// </summary>
    public string DocumentId { get; }

    /// <summary>
    /// Gets the page index of the evicted item
    /// </summary>
    public int PageIndex { get; }

    /// <summary>
    /// Gets the priority of the evicted item
    /// </summary>
    public CacheItemPriority Priority { get; }

    /// <summary>
    /// Initializes a new instance of the CacheEvictionEventArgs class
    /// </summary>
    public CacheEvictionEventArgs(string documentId, int pageIndex, CacheItemPriority priority)
    {
        DocumentId = documentId;
        PageIndex = pageIndex;
        Priority = priority;
    }
}

/// <summary>
/// Event arguments for cache statistics changes
/// </summary>
public class CacheStatisticsEventArgs : EventArgs
{
    /// <summary>
    /// Gets the current cache statistics
    /// </summary>
    public CacheStatistics Statistics { get; }

    /// <summary>
    /// Initializes a new instance of the CacheStatisticsEventArgs class
    /// </summary>
    /// <param name="statistics">The current statistics</param>
    public CacheStatisticsEventArgs(CacheStatistics statistics)
    {
        Statistics = statistics;
    }
}
