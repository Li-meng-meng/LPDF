# LPDF Lib - Facade Layer Solution

## Overview

LPDFLib is the high-level facade layer for the LPDF project, providing a user-friendly C# API for PDF document viewing and manipulation.

## Solution Structure

```
LPDFLib.sln
├── LPDFLib.Core          # Core interfaces and base types
│   ├── Interfaces/       # Core interface definitions
│   ├── Models/          # Data models and result types
│   ├── Exceptions/      # Custom exception types
│   └── Events/          # Event definitions and arguments
│
└── LPDFLib              # High-level facade implementation
    ├── Tools/           # PDF tools and tool management
    ├── Viewer/          # PDF viewer functionality
    ├── Annotations/     # Annotation types and handlers
    └── Events/          # Event handlers and routing
```

## Architecture

### Core Layer (LPDFLib.Core)
- **Interfaces**: Define contracts for documents, pages, annotations, viewers, and tools
- **Models**: Result types and data transfer objects
- **Exceptions**: Custom exception hierarchy for LPDF-specific errors
- **Events**: Event definitions for document lifecycle and user interactions

### Facade Layer (LPDFLib)
- **PDFDocument**: High-level document operations
- **PDFPage**: Page rendering and content access
- **PDFAnnotation**: Annotation creation and management
- **PDFViewer**: Document viewing and navigation
- **PDFToolManager**: Tool coordination and user interaction

## Key Components

### Document Management
```csharp
// Open a document
var result = await PDFDocument.OpenAsync("document.pdf");
if (result.IsSuccess) {
    var document = result.Document;
    // Access document properties
    int pageCount = document.PageCount;
    var page = document.GetPage(0);
}
```

### Viewer Operations
```csharp
// Create viewer and load document
var viewer = new PDFViewer();
var document = await viewer.OpenDocumentAsync("document.pdf");

// Navigate pages
viewer.GoToPage(5);
viewer.GoToNextPage();
viewer.GoToPreviousPage();

// Control zoom
viewer.Zoom = 1.5; // 150%
```

### Tool Management
```csharp
// Create tool manager
var toolManager = new PDFToolManager();

// Register tools
toolManager.RegisterTool(new SelectionTool());
toolManager.RegisterTool(new HandTool());
toolManager.RegisterTool(new HighlightTool());

// Activate a tool
var selectionTool = toolManager.GetTool<SelectionTool>();
toolManager.ActivateTool(selectionTool);
```

## Design Principles

1. **Interface-First Design**: All major components implement well-defined interfaces
2. **Event-Driven Architecture**: Components communicate through events for loose coupling
3. **MVVM Ready**: Designed to work seamlessly with MVVM patterns in WPF applications
4. **Exception Safety**: Custom exception hierarchy provides detailed error information
5. **Async Support**: Document operations support async/await patterns

## Dependencies

- .NET 8.0
- System.Drawing.Common (for bitmap operations)
- System.Memory (for performance optimizations)

## Next Steps

- [ ] T3.1.2: Define internal architecture (coordinate systems, caching, event routing)
- [ ] T3.2.1: Implement document domain model
- [ ] T3.3.1: Build LPDFToolManager central facade

## License

Part of the LPDF project.
