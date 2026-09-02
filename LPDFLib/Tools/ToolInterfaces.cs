using System;
using LPDF.Core.Interfaces;

namespace LPDF.Tools;

/// <summary>
/// Interface for tools that can handle keyboard input
/// </summary>
public interface IKeyboardTool
{
    /// <summary>
    /// Handles key down events
    /// </summary>
    /// <param name="sender">The event sender</param>
    /// <param name="key">The key that was pressed</param>
    /// <param name="modifiers">Keyboard modifier flags (Shift, Ctrl, Alt)</param>
    void OnKeyDown(object? sender, int key, int modifiers);

    /// <summary>
    /// Handles key up events
    /// </summary>
    /// <param name="sender">The event sender</param>
    /// <param name="key">The key that was released</param>
    /// <param name="modifiers">Keyboard modifier flags (Shift, Ctrl, Alt)</param>
    void OnKeyUp(object? sender, int key, int modifiers);
}

/// <summary>
/// Interface for tools that can be reset to default state
/// </summary>
public interface IResettableTool
{
    /// <summary>
    /// Resets the tool to its default state
    /// </summary>
    void Reset();
}

/// <summary>
/// Interface for tools that maintain state
/// </summary>
public interface IStatefulTool
{
    /// <summary>
    /// Gets the current state of the tool
    /// </summary>
    /// <returns>The tool state</returns>
    object GetState();

    /// <summary>
    /// Sets the state of the tool
    /// </summary>
    /// <param name="state">The state to set</param>
    void SetState(object state);
}

/// <summary>
/// Event arguments for tool registration
/// </summary>
public class ToolRegisteredEventArgs : EventArgs
{
    /// <summary>
    /// Gets the registered tool
    /// </summary>
    public ILPDFTool Tool { get; }

    /// <summary>
    /// Initializes a new instance of the ToolRegisteredEventArgs class
    /// </summary>
    /// <param name="tool">The registered tool</param>
    public ToolRegisteredEventArgs(ILPDFTool tool)
    {
        Tool = tool;
    }
}

/// <summary>
/// Event arguments for tool unregistration
/// </summary>
public class ToolUnregisteredEventArgs : EventArgs
{
    /// <summary>
    /// Gets the unregistered tool
    /// </summary>
    public ILPDFTool Tool { get; }

    /// <summary>
    /// Initializes a new instance of the ToolUnregisteredEventArgs class
    /// </summary>
    /// <param name="tool">The unregistered tool</param>
    public ToolUnregisteredEventArgs(ILPDFTool tool)
    {
        Tool = tool;
    }
}

/// <summary>
/// Event arguments for tool errors
/// </summary>
public class ToolErrorEventArgs : EventArgs
{
    /// <summary>
    /// Gets the tool that caused the error
    /// </summary>
    public ILPDFTool Tool { get; }

    /// <summary>
    /// Gets the error message
    /// </summary>
    public string ErrorMessage { get; }

    /// <summary>
    /// Gets the exception that occurred
    /// </summary>
    public Exception Exception { get; }

    /// <summary>
    /// Initializes a new instance of the ToolErrorEventArgs class
    /// </summary>
    /// <param name="tool">The tool that caused the error</param>
    /// <param name="errorMessage">The error message</param>
    /// <param name="exception">The exception</param>
    public ToolErrorEventArgs(ILPDFTool tool, string errorMessage, Exception exception)
    {
        Tool = tool;
        ErrorMessage = errorMessage;
        Exception = exception;
    }
}
