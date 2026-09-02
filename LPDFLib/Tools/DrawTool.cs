using LPDF.Core.Interfaces;

namespace LPDF.Tools;

/// <summary>
/// Base class for PDF drawing tools
/// </summary>
public abstract class DrawTool : ILPDFTool
{
    private bool _isActive;

    /// <inheritdoc/>
    public string Id { get; }

    /// <inheritdoc/>
    public string Name { get; }

    /// <inheritdoc/>
    public string Description { get; }

    /// <inheritdoc/>
    public string CursorType { get; protected set; }

    /// <summary>
    /// Gets a value indicating whether this tool is currently active
    /// </summary>
    public bool IsActive => _isActive;

    /// <summary>
    /// Initializes a new instance of the DrawTool class
    /// </summary>
    /// <param name="id">Unique identifier for the tool</param>
    /// <param name="name">Display name</param>
    /// <param name="description">Tool description</param>
    /// <param name="cursorType">Cursor type to display when active</param>
    protected DrawTool(string id, string name, string description, string cursorType = "Default")
    {
        Id = id;
        Name = name;
        Description = description;
        CursorType = cursorType;
    }

    /// <inheritdoc/>
    public virtual void OnActivated()
    {
        _isActive = true;
    }

    /// <inheritdoc/>
    public virtual void OnDeactivated()
    {
        _isActive = false;
    }

    /// <inheritdoc/>
    public abstract void OnMouseDown(object? sender, int x, int y, int button);

    /// <inheritdoc/>
    public abstract void OnMouseUp(object? sender, int x, int y, int button);

    /// <inheritdoc/>
    public abstract void OnMouseMove(object? sender, int x, int y);
}

/// <summary>
/// Selection tool for selecting and manipulating PDF elements
/// </summary>
public class SelectionTool : DrawTool
{
    /// <summary>
    /// Initializes a new instance of the SelectionTool class
    /// </summary>
    public SelectionTool() : base(
        "selection",
        "Selection",
        "Select and manipulate PDF elements",
        "Arrow")
    {
    }

    /// <inheritdoc/>
    public override void OnMouseDown(object? sender, int x, int y, int button)
    {
        // TODO: Implement selection logic
    }

    /// <inheritdoc/>
    public override void OnMouseUp(object? sender, int x, int y, int button)
    {
        // TODO: Implement selection completion
    }

    /// <inheritdoc/>
    public override void OnMouseMove(object? sender, int x, int y)
    {
        // TODO: Implement selection drag
    }
}

/// <summary>
/// Hand tool for panning the document view
/// </summary>
public class HandTool : DrawTool
{
    private int _lastX;
    private int _lastY;

    /// <summary>
    /// Initializes a new instance of the HandTool class
    /// </summary>
    public HandTool() : base(
        "hand",
        "Hand",
        "Pan the document view",
        "Hand")
    {
    }

    /// <inheritdoc/>
    public override void OnMouseDown(object? sender, int x, int y, int button)
    {
        if (button == 0) // Left mouse button
        {
            _lastX = x;
            _lastY = y;
        }
    }

    /// <inheritdoc/>
    public override void OnMouseUp(object? sender, int x, int y, int button)
    {
        // TODO: Complete panning operation
    }

    /// <inheritdoc/>
    public override void OnMouseMove(object? sender, int x, int y)
    {
        int deltaX = x - _lastX;
        int deltaY = y - _lastY;
        _lastX = x;
        _lastY = y;

        // TODO: Notify viewer to scroll by delta
    }
}

/// <summary>
/// Highlight tool for highlighting text
/// </summary>
public class HighlightTool : DrawTool
{
    private int _startX;
    private int _startY;
    private bool _isDrawing;

    /// <summary>
    /// Initializes a new instance of the HighlightTool class
    /// </summary>
    public HighlightTool() : base(
        "highlight",
        "Highlight",
        "Highlight text regions",
        "Cross")
    {
    }

    /// <inheritdoc/>
    public override void OnMouseDown(object? sender, int x, int y, int button)
    {
        if (button == 0) // Left mouse button
        {
            _startX = x;
            _startY = y;
            _isDrawing = true;
        }
    }

    /// <inheritdoc/>
    public override void OnMouseUp(object? sender, int x, int y, int button)
    {
        if (_isDrawing && button == 0) // Left mouse button
        {
            _isDrawing = false;

            // TODO: Create highlight annotation from (_startX, _startY) to (x, y)
        }
    }

    /// <inheritdoc/>
    public override void OnMouseMove(object? sender, int x, int y)
    {
        // TODO: Draw preview of highlight region
    }
}
