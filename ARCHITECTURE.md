# LPDF Facade Layer - Internal Architecture

## Overview

This document describes the internal architecture of the LPDF facade layer, including coordinate systems, caching strategies, and event routing mechanisms.

## Coordinate System

### PDF Coordinate Space

PDF documents use a point-based coordinate system where:
- **1 point = 1/72 inch** (approximately 0.353 mm)
- **Origin (0,0)** is typically at the bottom-left corner of the page
- **X-axis** increases from left to right
- **Y-axis** increases from bottom to top

### Coordinate Conversion

The facade layer provides seamless conversion between:
- **PDF coordinates** (points) - internal document space
- **Screen coordinates** (pixels) - display space
- **Zoom factors** - scaling between coordinate systems

```csharp
// Convert screen coordinates to PDF coordinates
var pdfPoint = PDFPoint.FromScreen(screenPoint, zoom, scrollOffset);

// Convert PDF coordinates to screen coordinates
var screenPoint = pdfPoint.ToScreen(zoom, scrollOffset);

// Convert between measurement units
var points = CoordinateSystem.InchesToPoints(8.5); // Letter width
var mm = CoordinateSystem.PointsToMillimeters(points);
```

### Coordinate Types

- **PDFPoint**: Represents a point in PDF coordinate space
- **PDFRectangle**: Represents a rectangle in PDF coordinate space
- **Screen conversions**: Automatic coordinate transformation with zoom and scroll

## Caching Strategy

### Cache Hierarchy

The facade layer implements a multi-level caching strategy:

#### 1. Page Render Cache
- **Purpose**: Cache rendered page bitmaps
- **Key**: Document ID + Page Index + Zoom Level
- **Eviction Policy**: LRU (Least Recently Used) with priority support
- **Memory Management**: Configurable memory limits with automatic eviction

#### 2. Cache Configuration

```csharp
// Default policy for page rendering
var policy = CachePolicy.CreateDefaultForPageRendering();
// - 20 pages max
// - 200MB memory limit
// - 10-minute sliding expiration
// - LRU eviction

// Memory-constrained policy
var constrained = CachePolicy.CreateMemoryConstrained(50); // 50MB limit
```

#### 3. Cache Features

- **Pre-rendering**: Automatically render adjacent pages
- **Multiple zoom levels**: Optional caching at multiple scales
- **Priority items**: High-priority items evicted last
- **Statistics tracking**: Memory usage, hit ratios, access patterns

### Cache Implementation

```csharp
// Create cache with policy
var cache = new PageRenderCache(policy);

// Cache a rendered page
cache.AddOrUpdate(documentId, pageIndex, zoom, renderedBitmap);

// Retrieve from cache
var cached = cache.Get(documentId, pageIndex, zoom);
if (cached != null) {
    // Use cached bitmap instead of re-rendering
}

// Monitor cache events
cache.ItemEvicted += (s, e) => {
    Console.WriteLine($"Evicted page {e.PageIndex} from cache");
};
```

## Event Routing System

### Central Event Router

The facade layer uses a central event router for coordinating events between components:

- **Decoupled communication**: Components don't need direct references
- **Type-safe events**: Strongly-typed event arguments
- **Async support**: Both sync and async event handlers
- **Error handling**: Isolated handler failures don't crash the system
- **Weak references**: Automatic cleanup of dead handlers

### Event Types

```csharp
// Document lifecycle events
DocumentOpenedEventArgs    // Document successfully opened
DocumentClosedEventArgs    // Document closed

// Navigation events
PageChangedEventArgs        // Current page changed
ZoomChangedEventArgs        // Zoom level changed

// Annotation events
AnnotationAddedEventArgs    // Annotation created
AnnotationRemovedEventArgs // Annotation deleted

// Cache events
CacheEvictionEventArgs     // Item evicted from cache
CacheStatisticsEventArgs   // Cache statistics changed
```

### Event Subscription

```csharp
var router = new PDFEventRouter();

// Subscribe to events
var subscription = router.Subscribe<PageChangedEventArgs>(
    subscriberId: "MyComponent",
    handler: (s, e) => {
        Console.WriteLine($"Page changed from {e.OldPage} to {e.NewPage}");
    },
    priority: 10,  // Higher priority = earlier execution
    filter: e => e.NewPage >= 0 // Optional filter
);

// Publish events
await router.PublishAsync(sender, new PageChangedEventArgs(oldPage, newPage));

// Cleanup
subscription.Dispose(); // Unsubscribe
```

### Event Router Features

- **Priority ordering**: Higher priority handlers execute first
- **Filtering**: Conditional handler execution
- **Async support**: Both sync and async handlers
- **Error isolation**: Handler exceptions don't affect other handlers
- **Automatic cleanup**: Dead handlers are automatically removed
- **Statistics**: Track subscription counts and routing errors

## Architecture Integration

### Component Communication Flow

```
User Action → UI Component → Event Router → PDF Components
                                   ↓
                            Cache System ← PDF Rendering
                                   ↓
                            Coordinate Transformations
```

### Example: Page Navigation

```csharp
// 1. User clicks "Next Page" button
viewer.GoToNextPage();

// 2. Viewer publishes page change event
await router.PublishAsync(this, new PageChangedEventArgs(oldPage, newPage));

// 3. Cache system receives event and pre-renders adjacent pages
cache.AddOrUpdate(documentId, newPage + 1, zoom, renderedPage);

// 4. UI components update their state
ui.UpdateDisplay(newPage);

// 5. Coordinate transformations ensure correct display
var screenRect = pdfPage.Bounds.ToScreen(zoom, scrollPosition);
```

### Memory Management Strategy

1. **Rendering Pipeline**:
   - Check cache first → Use cached bitmap if available
   - Render page if not cached → Store in cache
   - Evict old pages if memory limit exceeded

2. **Cache Priority**:
   - High priority: Current page + adjacent pages
   - Normal priority: Recently viewed pages
   - Low priority: Old pages far from current view

3. **Memory Limits**:
   - Default: 200MB for page cache
   - Configurable per application requirements
   - Automatic eviction when limits exceeded

## Design Principles

### 1. Separation of Concerns
- **Coordinate system**: Pure conversion logic, no side effects
- **Caching**: Independent memory management
- **Event routing**: Decoupled communication

### 2. Performance Optimization
- **Lazy evaluation**: Render pages only when needed
- **Pre-fetching**: Anticipate user navigation patterns
- **Memory efficiency**: Automatic cleanup of unused resources

### 3. Error Resilience
- **Exception isolation**: Component failures don't crash the system
- **Graceful degradation**: Continue functioning with reduced performance
- **Recovery mechanisms**: Automatic cleanup and retry logic

### 4. Extensibility
- **Plugin architecture**: Easy to add new tools and features
- **Event-driven**: New components can subscribe to existing events
- **Configuration-driven**: Cache policies and behavior are configurable

## Usage Patterns

### Opening a Document

```csharp
// Create components
var viewer = new PDFViewer();
var cache = new PageRenderCache();
var router = new PDFEventRouter();

// Wire up event routing
router.Subscribe<DocumentOpenedEventArgs>(
    "cache", async (s, e) => {
        // Pre-render first few pages
        for (int i = 0; i < 3; i++) {
            var page = e.Document.GetPage(i);
            cache.AddOrUpdate(e.Document.FilePath, i, 1.0, page.Render());
        }
    }
);

// Open document
var document = await viewer.OpenDocumentAsync("document.pdf");
```

### Coordinate Conversion Example

```csharp
// User clicks at screen coordinates (100, 50)
var clickPoint = new Point(100, 50);

// Convert to PDF coordinates
var pdfPoint = PDFPoint.FromScreen(clickPoint, zoom: 1.5, scrollOffset: new Point(10, 20));

// Check if point is within an annotation
if (annotation.Bounds.Contains(pdfPoint)) {
    // User clicked on annotation
}
```

### Cache Monitoring

```csharp
var cache = new PageRenderCache();

// Monitor cache statistics
cache.StatisticsChanged += (s, e) => {
    var stats = e.Statistics;
    Console.WriteLine($"Cache: {stats.ItemCount} items, {stats.MemoryUsagePercent:F1}% memory");
    if (stats.MemoryUsagePercent > 90) {
        Console.WriteLine("Warning: Cache nearly full");
    }
};
```

## Configuration Examples

### High-Performance Configuration

```csharp
var policy = new CachePolicy {
    MaxItems = 50,
    MaxMemoryBytes = 500 * 1024 * 1024, // 500MB
    SlidingExpiration = TimeSpan.FromMinutes(20),
    PreRenderAdjacentPages = true,
    PreRenderCount = 3,
    CacheMultipleZoomLevels = true
};
```

### Memory-Constrained Configuration

```csharp
var policy = new CachePolicy {
    MaxItems = 5,
    MaxMemoryBytes = 20 * 1024 * 1024, // 20MB
    SlidingExpiration = TimeSpan.FromMinutes(2),
    PreRenderAdjacentPages = false,
    CacheMultipleZoomLevels = false
};
```

## Future Enhancements

- **Distributed caching**: Share cache across multiple processes
- **Persistent cache**: Save rendered pages to disk
- **Predictive pre-rendering**: ML-based page prediction
- **Adaptive quality**: Dynamic resolution based on zoom level
- **Memory-mapped files**: Direct file mapping for large PDFs

## Summary

The LPDF facade layer architecture provides:

✅ **Efficient coordinate transformation** between PDF and screen spaces
✅ **Intelligent caching** with configurable policies and automatic eviction
✅ **Decoupled event routing** for component communication
✅ **Memory management** with configurable limits and priority support
✅ **Extensible design** for adding new features and components

This architecture enables high-performance PDF viewing while maintaining clean separation of concerns and flexibility for future enhancements.
