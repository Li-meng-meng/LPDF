# LPDF Performance Benchmarks

## Overview

This directory contains performance benchmarks for LPDF using BenchmarkDotNet. These benchmarks establish performance baselines and detect performance regressions across different application operations.

## Benchmark Framework

- **Framework**: BenchmarkDotNet 0.14.0
- **Memory Diagnostics**: Enabled
- **Ordering**: Fastest to slowest
- **Output**: Detailed performance reports with statistical analysis

## Performance Baselines

### Startup Performance

| Metric | Target | Measurement Method |
|--------|--------|-------------------|
| Cold Start Time | < 2s | Process creation to first render |
| Warm Start Time | < 0.5s | Subsequent launches with cache |
| Idle Memory Usage | < 50MB | After document close |
| Library Load Time | < 100ms | Native library initialization |
| Resource Loading | < 50ms | Theme resource dictionaries |
| DI Container Setup | < 200ms | Service registration and resolution |

### Document Operations

| Metric | Target | Test Scenario |
|--------|--------|--------------|
| Single Page Load | < 50ms | 1-page document |
| Small Document (10 pages) | < 200ms | Standard document |
| Medium Document (50 pages) | < 800ms | Typical document |
| Large Document (100 pages) | < 2s | Large document |
| Page Rendering (100% zoom) | < 100ms | Single page rendering |
| Text Extraction (100 pages) | < 1s | Full document text extraction |
| Annotation Save (20 items) | < 500ms | Moderate annotation count |
| Document Search (100 pages) | < 1s | Full-text search |
| Large Document Memory (100 pages) | < 200MB | Memory usage ceiling |

### Rendering Performance

| Metric | Target | Test Scenario |
|--------|--------|--------------|
| Simple Page Rendering | < 50ms | Basic text and graphics |
| Complex Page Rendering | < 200ms | Forms, annotations, graphics |
| Annotated Page Rendering | < 300ms | Heavy annotation layer |
| Image Export (1MB) | < 500ms | Single page to image |
| Image Export (10MB) | < 2s | Large page to image |

## Building and Running Benchmarks

### Prerequisites

1. .NET 10.0 SDK or later
2. BenchmarkDotNet 0.14.0
3. Release build configuration for accurate measurements

### Build Commands

```bash
# Navigate to performance directory
cd E:/LPDF/LPDF/Tests/Performance

# Restore packages
dotnet restore

# Build benchmarks (use Release for accurate measurements)
dotnet build --configuration Release
```

### Running Benchmarks

```bash
# Run all benchmarks
dotnet run --configuration Release

# Run specific benchmark class
dotnet run --configuration Release -- --filter "StartupBenchmarks"

# Run specific benchmark method
dotnet run --configuration Release -- --filter "ColdStart_StartupTime"

# Run with custom configuration
dotnet run --configuration Release -- --job=Short --iterationTime=250

# Run with memory diagnostics
dotnet run --configuration Release -- --memory-diagnosers

# Generate detailed report
dotnet run --configuration Release -- --exporters=html,markdown,csv
```

### Benchmark Configurations

```bash
# Quick run (development)
dotnet run --configuration Release -- --job=Short

# Full run (CI/CD)
dotnet run --configuration Release -- --job=Medium

# Extended run (detailed analysis)
dotnet run --configuration Release -- --job=Long

# Custom iteration count
dotnet run --configuration Release -- --minIterationCount=15 --maxIterationCount=30

# Warmup iterations
dotnet run --configuration Release -- --warmupCount=5
```

## Benchmark Categories

### 1. Startup Benchmarks (`StartupBenchmarks`)

Tests application initialization performance:
- Cold start vs warm start times
- Memory usage during initialization
- Library loading performance
- Resource dictionary loading
- Dependency injection setup
- Logging system initialization

### 2. Document Operation Benchmarks (`DocumentOperationBenchmarks`)

Tests core PDF operations performance:
- Document loading at various sizes
- Page rendering at different zoom levels
- Text extraction performance
- Annotation save performance
- Full-text search performance
- Memory usage for large documents
- Image export/rendering performance
- Page rotation operations

### 3. UI Performance Benchmarks (TODO)

Planned UI performance tests:
- Control rendering performance
- Theme switching performance
- Animation smoothness
- Input response time
- Scrolling performance

### 4. Memory Benchmarks (TODO)

Planned memory performance tests:
- Memory leak detection
- Memory pressure handling
- Garbage collection performance
- Resource cleanup verification

## Writing New Benchmarks

### Basic Benchmark Template

```csharp
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;

[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[RankColumn]
public class YourOperationBenchmarks
{
    [Benchmark]
    [Arguments(10)]
    [Arguments(100)]
    public void YourOperation_OperationSize(int size)
    {
        // Benchmark code here
        // Use Thread.Sleep for placeholder operations
    }
}
```

### Performance Assertion Pattern

```csharp
[Benchmark]
public void PerformanceCriticalOperation()
{
    var stopwatch = Stopwatch.StartNew();
    
    // Perform operation
    PerformOperation();
    
    stopwatch.Stop();
    
    // Assert against baseline
    if (stopwatch.ElapsedMilliseconds > Baseline)
    {
        throw new Exception($"Performance exceeded baseline: {stopwatch.ElapsedMilliseconds}ms");
    }
}
```

### Memory Testing Pattern

```csharp
[Benchmark]
public void MemoryIntensiveOperation()
{
    var initialMemory = GC.GetTotalMemory(true);
    
    // Perform operation
    PerformMemoryIntensiveOperation();
    
    var finalMemory = GC.GetTotalMemory(false);
    var memoryUsed = finalMemory - initialMemory;
    
    // Assert memory limits
    if (memoryUsed > MaxMemoryLimit)
    {
        throw new Exception($"Memory usage exceeded limit: {memoryUsed / (1024 * 1024)}MB");
    }
}
```

## Performance Regression Detection

### Baseline Comparison

```bash
# Run benchmarks and save baseline
dotnet run --configuration Release -- --artifacts=./baselines/baseline1

# After changes, run again
dotnet run --configuration Release -- --artifacts=./baselines/baseline2

# Compare results (manual or tool-assisted)
# Look for significant deviations from baseline
```

### Acceptable Performance Variance

- **Tolerance**: ±5% from baseline
- **Warning Threshold**: ±10% from baseline
- **Failure Threshold**: ±15% from baseline

### Continuous Integration Integration

```yaml
# .github/workflows/performance.yml
- name: Run Performance Benchmarks
  run: |
    cd LPDF/Tests/Performance
    dotnet run --configuration Release -- --exporters=csv
  timeout-minutes: 15

- name: Check Performance Regression
  run: |
    # Compare with baseline and fail if regression detected
    python scripts/check_performance.py
```

## Benchmark Results Analysis

### Result Files Location

BenchmarkDotNet generates results in:
- `BenchmarkDotNet.Artifacts/results/` - Detailed results
- `BenchmarkDotNet.Artifacts/` - Various export formats

### Key Metrics to Monitor

1. **Mean (Average)**: Typical performance
2. **StdDev (Standard Deviation)**: Consistency
3. **Allocated Memory**: Memory efficiency
4. **Gen0/1/2 Collections**: GC pressure
5. **Operations/Second**: Throughput

### Interpreting Results

```
| Method                    | Mean      | StdDev    | Allocated |
|--------------------------|----------|-----------|-----------|
| ColdStart_StartupTime    | 1,234 ms | 12.5 ms   | 45.2 MB   |
| WarmStart_StartupTime    | 234 ms   | 8.2 ms    | 12.1 MB   |

Mean: Average execution time
StdDev: Consistency (lower is better)
Allocated: Memory allocated per operation
```

## Performance Best Practices

1. **Always use Release builds** for accurate measurements
2. **Run multiple iterations** to get consistent results
3. **Monitor memory allocations** alongside execution time
4. **Profile bottlenecks** when performance degrades
5. **Establish baselines** before optimizations
6. **Document performance targets** for all operations
7. **Test realistic scenarios** with representative data

## Troubleshooting

### Common Issues

**Issue**: Benchmarks show inconsistent results
```bash
Solution: Increase iteration count and warmup time
dotnet run --configuration Release -- --minIterationCount=30 --warmupCount=10
```

**Issue**: Memory usage seems too high
```bash
Solution: Run with detailed memory diagnostics
dotnet run --configuration Release -- --memory-diagnosers --disasm
```

**Issue**: Benchmarks take too long
```bash
Solution: Use shorter job configuration
dotnet run --configuration Release -- --job=Short
```

## Performance Optimization Workflow

1. **Establish baseline** - Run benchmarks before optimization
2. **Profile bottlenecks** - Use profiler to identify slow code
3. **Implement optimization** - Make targeted improvements
4. **Verify improvement** - Run benchmarks again
5. **Check regressions** - Ensure no other performance degradation
6. **Update documentation** - Document new performance characteristics

## Resources

- [BenchmarkDotNet Documentation](https://benchmarkdotnet.net/)
- [Performance Testing Best Practices](https://docs.microsoft.com/en-us/archive/blogs/vance/status-of-performance-testing)
- [Memory Profiling in .NET](https://docs.microsoft.com/en-us/dotnet/core/diagnostics/debug-memory-leaks)

## Contributing

When adding performance benchmarks:

1. **Set realistic targets** based on user requirements
2. **Document assumptions** clearly in benchmark comments
3. **Use representative data** for test scenarios
4. **Include memory diagnostics** for memory-intensive operations
5. **Update baseline documentation** when targets change
6. **Add regression checks** in CI/CD pipeline

---

**Last Updated**: 2026-08-22  
**Maintainer**: LPDF-Quality-Lead  
**Benchmark Framework**: BenchmarkDotNet 0.14.0  
**Target Performance**: See baseline tables above