using LPDF.Core.Interfaces;
using LPDF.Viewer;
using LPDF.Events;

namespace LPDF.Tools;

/// <summary>
/// Central manager for PDF viewing and editing tools - complete facade implementation
/// </summary>
public class PDFToolManager : ILPDFToolManager, IDisposable
{
    private readonly Dictionary<string, ILPDFTool> _tools;
    private readonly Stack<ILPDFTool> _toolHistory;
    private readonly Dictionary<string, object> _toolState;
    private ILPDFTool? _activeTool;
    private PDFViewer? _viewer;
    private bool _disposed;

    /// <inheritdoc/>
    public ILPDFTool? ActiveTool => _activeTool;

    /// <inheritdoc/>
    public IReadOnlyList<ILPDFTool> AvailableTools => _tools.Values.ToList();

    /// <summary>
    /// Gets the associated PDF viewer
    /// </summary>
    public PDFViewer? Viewer => _viewer;

    /// <summary>
    /// Gets the tool history stack
    /// </summary>
    public IReadOnlyList<ILPDFTool> ToolHistory => _toolHistory.ToList();

    /// <summary>
    /// Gets a value indicating whether tool switching is enabled
    /// </summary>
    public bool ToolSwitchingEnabled { get; set; } = true;

    /// <summary>
    /// Gets the maximum history size
    /// </summary>
    public int MaxHistorySize { get; set; } = 20;

    /// <summary>
    /// Event raised when a tool is activated
    /// </summary>
    public event EventHandler<ToolActivatedEventArgs>? ToolActivated;

    /// <summary>
    /// Event raised when a tool is deactivated
    /// </summary>
    public event EventHandler<ToolDeactivatedEventArgs>? ToolDeactivated;

    /// <summary>
    /// Event raised when a tool is registered
    /// </summary>
    public event EventHandler<ToolRegisteredEventArgs>? ToolRegistered;

    /// <summary>
    /// Event raised when a tool is unregistered
    /// </summary>
    public event EventHandler<ToolUnregisteredEventArgs>? ToolUnregistered;

    /// <summary>
    /// Event raised when an error occurs in tool operation
    /// </summary>
    public event EventHandler<ToolErrorEventArgs>? ToolError;

    /// <summary>
    /// Initializes a new instance of the PDFToolManager class
    /// </summary>
    public PDFToolManager()
    {
        _tools = new Dictionary<string, ILPDFTool>();
        _toolHistory = new Stack<ILPDFTool>();
        _toolState = new Dictionary<string, object>();
    }

    /// <summary>
    /// Initializes a new instance of the PDFToolManager class with a viewer
    /// </summary>
    /// <param name="viewer">The PDF viewer to associate with</param>
    public PDFToolManager(PDFViewer viewer) : this()
    {
        _viewer = viewer;
    }

    /// <inheritdoc/>
    public void ActivateTool(ILPDFTool tool)
    {
        if (tool == null)
            throw new ArgumentNullException(nameof(tool));

        if (_disposed)
            throw new ObjectDisposedException(nameof(PDFToolManager));

        if (!ToolSwitchingEnabled)
            return;

        try
        {
            // Save current tool to history
            if (_activeTool != null)
            {
                _toolHistory.Push(_activeTool);
                SaveToolState(_activeTool);

                // Limit history size
                while (_toolHistory.Count > MaxHistorySize)
                {
                    _toolHistory.Pop();
                }

                _activeTool.OnDeactivated();
                OnToolDeactivated(new ToolDeactivatedEventArgs(_activeTool));
            }

            // Activate new tool
            _activeTool = tool;
            LoadToolState(tool);
            tool.OnActivated();

            OnToolActivated(new ToolActivatedEventArgs(tool));
        }
        catch (Exception ex)
        {
            OnToolError(new ToolErrorEventArgs(tool, "Tool activation failed", ex));
            throw;
        }
    }

    /// <inheritdoc/>
    public void DeactivateTool()
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(PDFToolManager));

        if (_activeTool != null)
        {
            try
            {
                var tool = _activeTool;
                _activeTool = null;

                SaveToolState(tool);
                tool.OnDeactivated();

                OnToolDeactivated(new ToolDeactivatedEventArgs(tool));
            }
            catch (Exception ex)
            {
                OnToolError(new ToolErrorEventArgs(_activeTool, "Tool deactivation failed", ex));
            }
        }
    }

    /// <summary>
    /// Activates a tool by its ID
    /// </summary>
    /// <param name="toolId">The tool ID to activate</param>
    /// <returns>True if the tool was found and activated</returns>
    public bool ActivateToolById(string toolId)
    {
        if (string.IsNullOrEmpty(toolId))
            return false;

        if (_tools.TryGetValue(toolId, out var tool))
        {
            ActivateTool(tool);
            return true;
        }

        return false;
    }

    /// <summary>
    /// Activates the previous tool in history
    /// </summary>
    /// <returns>True if there was a previous tool to activate</returns>
    public bool ActivatePreviousTool()
    {
        if (_toolHistory.Count > 0)
        {
            var previousTool = _toolHistory.Pop();
            ActivateTool(previousTool);
            return true;
        }

        return false;
    }

    /// <summary>
    /// Switches to a specific tool type
    /// </summary>
    /// <typeparam name="T">The type of tool to switch to</typeparam>
    /// <returns>True if the tool was found and activated</returns>
    public bool SwitchToTool<T>() where T : class, ILPDFTool
    {
        var tool = GetTool<T>();
        if (tool != null)
        {
            ActivateTool(tool);
            return true;
        }
        return false;
    }

    /// <inheritdoc/>
    public void RegisterTool(ILPDFTool tool)
    {
        if (tool == null)
            throw new ArgumentNullException(nameof(tool));

        if (_disposed)
            throw new ObjectDisposedException(nameof(PDFToolManager));

        try
        {
            if (!_tools.ContainsKey(tool.Id))
            {
                _tools[tool.Id] = tool;
                OnToolRegistered(new ToolRegisteredEventArgs(tool));
            }
        }
        catch (Exception ex)
        {
            OnToolError(new ToolErrorEventArgs(tool, "Tool registration failed", ex));
            throw;
        }
    }

    /// <inheritdoc/>
    public void UnregisterTool(ILPDFTool tool)
    {
        if (tool == null)
            throw new ArgumentNullException(nameof(tool));

        if (_disposed)
            throw new ObjectDisposedException(nameof(PDFToolManager));

        try
        {
            if (_activeTool == tool)
            {
                DeactivateTool();
            }

            _tools.Remove(tool.Id);
            _toolState.Remove(tool.Id);

            OnToolUnregistered(new ToolUnregisteredEventArgs(tool));
        }
        catch (Exception ex)
        {
            OnToolError(new ToolErrorEventArgs(tool, "Tool unregistration failed", ex));
            throw;
        }
    }

    /// <summary>
    /// Registers multiple tools at once
    /// </summary>
    /// <param name="tools">The tools to register</param>
    public void RegisterTools(params ILPDFTool[] tools)
    {
        if (tools == null)
            throw new ArgumentNullException(nameof(tools));

        foreach (var tool in tools)
        {
            RegisterTool(tool);
        }
    }

    /// <inheritdoc/>
    public T? GetTool<T>() where T : class, ILPDFTool
    {
        return _tools.Values.OfType<T>().FirstOrDefault();
    }

    /// <summary>
    /// Gets a tool by its ID
    /// </summary>
    /// <param name="toolId">The tool ID</param>
    /// <returns>The tool, or null if not found</returns>
    public ILPDFTool? GetToolById(string toolId)
    {
        if (string.IsNullOrEmpty(toolId))
            return null;

        _tools.TryGetValue(toolId, out var tool);
        return tool;
    }

    /// <summary>
    /// Gets all tools of a specific type
    /// </summary>
    /// <typeparam name="T">The type of tools to retrieve</typeparam>
    /// <returns>All tools of the specified type</returns>
    public IEnumerable<T> GetTools<T>() where T : class, ILPDFTool
    {
        return _tools.Values.OfType<T>();
    }

    /// <summary>
    /// Associates a viewer with this tool manager
    /// </summary>
    /// <param name="viewer">The PDF viewer to associate</param>
    public void SetViewer(PDFViewer viewer)
    {
        _viewer = viewer;
    }

    /// <summary>
    /// Forwards mouse events to the active tool
    /// </summary>
    /// <param name="sender">The event sender</param>
    /// <param name="x">Mouse X coordinate</param>
    /// <param name="y">Mouse Y coordinate</param>
    /// <param name="button">Mouse button (0=left, 1=middle, 2=right)</param>
    public void OnMouseDown(object? sender, int x, int y, int button)
    {
        _activeTool?.OnMouseDown(sender, x, y, button);
    }

    /// <summary>
    /// Forwards mouse events to the active tool
    /// </summary>
    /// <param name="sender">The event sender</param>
    /// <param name="x">Mouse X coordinate</param>
    /// <param name="y">Mouse Y coordinate</param>
    /// <param name="button">Mouse button (0=left, 1=middle, 2=right)</param>
    public void OnMouseUp(object? sender, int x, int y, int button)
    {
        _activeTool?.OnMouseUp(sender, x, y, button);
    }

    /// <summary>
    /// Forwards mouse events to the active tool
    /// </summary>
    /// <param name="sender">The event sender</param>
    /// <param name="x">Mouse X coordinate</param>
    /// <param name="y">Mouse Y coordinate</param>
    public void OnMouseMove(object? sender, int x, int y)
    {
        _activeTool?.OnMouseMove(sender, x, y);
    }

    /// <summary>
    /// Forwards key events to the active tool
    /// </summary>
    /// <param name="sender">The event sender</param>
    /// <param name="key">The key code</param>
    /// <param name="modifiers">Keyboard modifiers (1=Shift, 2=Ctrl, 4=Alt)</param>
    public void OnKeyDown(object? sender, int key, int modifiers)
    {
        if (_activeTool is IKeyboardTool keyboardTool)
        {
            keyboardTool.OnKeyDown(sender, key, modifiers);
        }
    }

    /// <summary>
    /// Forwards key events to the active tool
    /// </summary>
    /// <param name="sender">The event sender</param>
    /// <param name="key">The key code</param>
    /// <param name="modifiers">Keyboard modifiers (1=Shift, 2=Ctrl, 4=Alt)</param>
    public void OnKeyUp(object? sender, int key, int modifiers)
    {
        if (_activeTool is IKeyboardTool keyboardTool)
        {
            keyboardTool.OnKeyUp(sender, key, modifiers);
        }
    }

    /// <summary>
    /// Resets all tools to their default state
    /// </summary>
    public void ResetAllTools()
    {
        DeactivateTool();
        _toolHistory.Clear();
        _toolState.Clear();

        foreach (var tool in _tools.Values)
        {
            if (tool is IResettableTool resettable)
            {
                resettable.Reset();
            }
        }
    }

    /// <summary>
    /// Gets the current state of a tool
    /// </summary>
    /// <param name="toolId">The tool ID</param>
    /// <returns>The tool state, or null if not found</returns>
    public object? GetToolState(string toolId)
    {
        _toolState.TryGetValue(toolId, out var state);
        return state;
    }

    /// <summary>
    /// Sets the state of a tool
    /// </summary>
    /// <param name="toolId">The tool ID</param>
    /// <param name="state">The state to set</param>
    public void SetToolState(string toolId, object state)
    {
        _toolState[toolId] = state;
    }

    /// <summary>
    /// Saves the current state of a tool
    /// </summary>
    /// <param name="tool">The tool to save state for</param>
    private void SaveToolState(ILPDFTool tool)
    {
        if (tool is IStatefulTool stateful)
        {
            _toolState[tool.Id] = stateful.GetState();
        }
    }

    /// <summary>
    /// Loads the saved state of a tool
    /// </summary>
    /// <param name="tool">The tool to load state for</param>
    private void LoadToolState(ILPDFTool tool)
    {
        if (tool is IStatefulTool stateful && _toolState.TryGetValue(tool.Id, out var state))
        {
            stateful.SetState(state);
        }
    }

    /// <summary>
    /// Raises the ToolActivated event
    /// </summary>
    protected virtual void OnToolActivated(ToolActivatedEventArgs e)
    {
        ToolActivated?.Invoke(this, e);
    }

    /// <summary>
    /// Raises the ToolDeactivated event
    /// </summary>
    protected virtual void OnToolDeactivated(ToolDeactivatedEventArgs e)
    {
        ToolDeactivated?.Invoke(this, e);
    }

    /// <summary>
    /// Raises the ToolRegistered event
    /// </summary>
    protected virtual void OnToolRegistered(ToolRegisteredEventArgs e)
    {
        ToolRegistered?.Invoke(this, e);
    }

    /// <summary>
    /// Raises the ToolUnregistered event
    /// </summary>
    protected virtual void OnToolUnregistered(ToolUnregisteredEventArgs e)
    {
        ToolUnregistered?.Invoke(this, e);
    }

    /// <summary>
    /// Raises the ToolError event
    /// </summary>
    protected virtual void OnToolError(ToolErrorEventArgs e)
    {
        ToolError?.Invoke(this, e);
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_disposed)
            return;

        DeactivateTool();
        _tools.Clear();
        _toolHistory.Clear();
        _toolState.Clear();
        _disposed = true;

        GC.SuppressFinalize(this);
    }
}

/// <summary>
/// Event arguments for tool activated events
/// </summary>
public class ToolActivatedEventArgs : EventArgs
{
    /// <summary>
    /// Gets the tool that was activated
    /// </summary>
    public ILPDFTool Tool { get; }

    /// <summary>
    /// Initializes a new instance of the ToolActivatedEventArgs class
    /// </summary>
    /// <param name="tool">The activated tool</param>
    public ToolActivatedEventArgs(ILPDFTool tool)
    {
        Tool = tool;
    }
}

/// <summary>
/// Event arguments for tool deactivated events
/// </summary>
public class ToolDeactivatedEventArgs : EventArgs
{
    /// <summary>
    /// Gets the tool that was deactivated
    /// </summary>
    public ILPDFTool Tool { get; }

    /// <summary>
    /// Initializes a new instance of the ToolDeactivatedEventArgs class
    /// </summary>
    /// <param name="tool">The deactivated tool</param>
    public ToolDeactivatedEventArgs(ILPDFTool tool)
    {
        Tool = tool;
    }
}
