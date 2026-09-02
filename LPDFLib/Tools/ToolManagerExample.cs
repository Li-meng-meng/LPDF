using LPDF.Core.Interfaces;
using LPDF.Viewer;

namespace LPDF.Tools;

/// <summary>
/// Example demonstrating the LPDFToolManager as a central facade
/// </summary>
public class PDFToolManagerExample
{
    /// <summary>
    /// Creates and configures a complete PDF tool manager system
    /// </summary>
    /// <param name="viewer">The PDF viewer to integrate with</param>
    /// <returns>A configured tool manager</returns>
    public static PDFToolManager CreateToolManager(PDFViewer viewer)
    {
        var toolManager = new PDFToolManager(viewer);

        // Register standard tools
        var selectionTool = new SelectionTool();
        var handTool = new HandTool();
        var highlightTool = new HighlightTool();
        var textTool = new TextAnnotationTool();
        var drawingTool = new FreehandDrawTool();

        toolManager.RegisterTools(
            selectionTool,
            handTool,
            highlightTool,
            textTool,
            drawingTool
        );

        // Set default tool
        toolManager.ActivateTool(selectionTool);

        return toolManager;
    }

    /// <summary>
    /// Demonstrates tool switching and state management
    /// </summary>
    /// <param name="toolManager">The tool manager</param>
    public static void DemonstrateToolSwitching(PDFToolManager toolManager)
    {
        // Subscribe to events
        toolManager.ToolActivated += (s, e) =>
        {
            Console.WriteLine($"Activated tool: {e.Tool.Name}");
        };

        toolManager.ToolDeactivated += (s, e) =>
        {
            Console.WriteLine($"Deactivated tool: {e.Tool.Name}");
        };

        // Switch between tools
        toolManager.ActivateToolById("hand");

        // Wait for user interaction
        // Then switch back to selection
        toolManager.SwitchToTool<SelectionTool>();

        // Demonstrate tool history
        if (toolManager.ActivatePreviousTool())
        {
            Console.WriteLine("Switched to previous tool");
        }
    }

    /// <summary>
    /// Demonstrates undo/redo integration with tool operations
    /// </summary>
    /// <param name="toolManager">The tool manager</param>
    /// <param name="undoManager">The undo manager</param>
    public static void DemonstrateUndoRedo(PDFToolManager toolManager, PDFUndoManager undoManager)
    {
        // Subscribe to undo/redo events
        undoManager.StateChanged += (s, e) =>
        {
            Console.WriteLine($"Undo available: {e.CanUndo}, Redo available: {e.CanRedo}");
        };

        // Example: User creates an annotation with the highlight tool
        var highlightTool = toolManager.GetTool<HighlightTool>();
        if (highlightTool != null)
        {
            toolManager.ActivateTool(highlightTool);

            // Simulate user creating annotation (demonstration only)
            // Actual implementation would use real PDFAnnotation API
            var page = toolManager.Viewer?.CurrentDocument?.GetPage(0) as PDFPage;
            if (page != null)
            {
                // TODO: Create highlight annotation using actual LPDF API when available
                // var annotation = PDFAnnotation.CreateHighlight(page, 100, 100, 200, 50);

                Console.WriteLine("Highlight annotation would be created here");

                // Create undoable operation
                // var operation = new AddAnnotationOperation(page, annotation);
                // undoManager.ExecuteAsync(operation).Wait();

                // User can now undo the annotation
                // if (undoManager.CanUndo)
                // {
                //     Console.WriteLine($"Can undo: {undoManager.GetNextUndoDescription()}");
                // }
            }
        }
    }

    /// <summary>
    /// Demonstrates event forwarding from tool manager to viewer
    /// Note: This example shows the conceptual pattern - actual implementation would use WPF-specific event handling
    /// </summary>
    /// <param name="toolManager">The tool manager</param>
    public static void SetupEventForwarding(PDFToolManager toolManager)
    {
        // In WPF, event forwarding would be set up differently:
        // - Mouse events: UIElement.MouseDown, MouseUp, MouseMove
        // - Key events: UIElement.KeyDown, KeyUp
        // The tool manager now accepts basic int parameters instead of Windows Forms event args

        // Example conceptual pattern (actual implementation would be in WPF code-behind or view):
        // void OnMouseDown(object sender, MouseButtonEventArgs e)
        // {
        //     toolManager.OnMouseDown(sender, (int)e.GetPosition(null).X, (int)e.GetPosition(null).Y, (int)e.ChangedButton);
        // }
    }

    /// <summary>
    /// Demonstrates tool state persistence
    /// </summary>
    /// <param name="toolManager">The tool manager</param>
    public static void DemonstrateStatePersistence(PDFToolManager toolManager)
    {
        // Save current tool state
        var currentTool = toolManager.ActiveTool;
        if (currentTool != null)
        {
            toolManager.SetToolState(currentTool.Id, new
            {
                Color = "#FFFF00",  // Yellow in hex
                Thickness = 2.0,
                Opacity = 0.5
            });
        }

        // Switch to another tool
        toolManager.ActivateToolById("hand");

        // Switch back - state should be restored
        if (currentTool != null)
        {
            toolManager.ActivateTool(currentTool);

            // State should be restored automatically for IStatefulTool
        }
    }
}

/// <summary>
/// Text annotation tool for adding text notes
/// </summary>
public class TextAnnotationTool : DrawTool
{
    public TextAnnotationTool() : base(
        "text-annotation",
        "Text Annotation",
        "Add text annotations to PDF",
        "IBeam")
    {
    }

    public override void OnMouseDown(object? sender, int x, int y, int button)
    {
        if (button == 0) // Left mouse button
        {
            // TODO: Create text input dialog at mouse position
            // Then create text annotation
        }
    }

    public override void OnMouseUp(object? sender, int x, int y, int button)
    {
        // Complete text annotation creation
    }

    public override void OnMouseMove(object? sender, int x, int y)
    {
        // Update text position preview
    }
}

/// <summary>
/// Freehand drawing tool for sketches
/// </summary>
public class FreehandDrawTool : DrawTool, IStatefulTool
{
    private List<(int x, int y)> _currentPath;
    private string _currentColor = "#000000";  // Black in hex
    private float _currentThickness = 2.0f;

    public FreehandDrawTool() : base(
        "freehand-draw",
        "Freehand Draw",
        "Draw freehand annotations",
        "Cross")
    {
        _currentPath = new List<(int, int)>();
    }

    public override void OnMouseDown(object? sender, int x, int y, int button)
    {
        if (button == 0) // Left mouse button
        {
            _currentPath.Clear();
            _currentPath.Add((x, y));
        }
    }

    public override void OnMouseUp(object? sender, int x, int y, int button)
    {
        if (_currentPath.Count > 1)
        {
            // TODO: Create path annotation from _currentPath
        }
    }

    public override void OnMouseMove(object? sender, int x, int y)
    {
        _currentPath.Add((x, y));
        // TODO: Draw path preview
    }

    public object GetState()
    {
        return new
        {
            Color = _currentColor,
            Thickness = _currentThickness
        };
    }

    public void SetState(object state)
    {
        if (state != null)
        {
            var stateType = state.GetType();
            var colorProperty = stateType.GetProperty("Color");
            var thicknessProperty = stateType.GetProperty("Thickness");

            if (colorProperty != null && colorProperty.PropertyType == typeof(string))
            {
                _currentColor = (string)colorProperty.GetValue(state) ?? "#000000";
            }

            if (thicknessProperty != null && thicknessProperty.PropertyType == typeof(float))
            {
                _currentThickness = (float)thicknessProperty.GetValue(state);
            }
        }
    }
}
