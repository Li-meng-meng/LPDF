using System;
using System.Collections.Generic;
using System.Drawing;

namespace LPDF.Core.Interfaces;

/// <summary>
/// Defines the interface for managing PDF viewing and editing tools
/// </summary>
public interface ILPDFToolManager
{
    /// <summary>
    /// Gets the currently active tool
    /// </summary>
    ILPDFTool? ActiveTool { get; }

    /// <summary>
    /// Gets the collection of available tools
    /// </summary>
    IReadOnlyList<ILPDFTool> AvailableTools { get; }

    /// <summary>
    /// Activates the specified tool
    /// </summary>
    /// <param name="tool">The tool to activate</param>
    void ActivateTool(ILPDFTool tool);

    /// <summary>
    /// Deactivates the current tool
    /// </summary>
    void DeactivateTool();

    /// <summary>
    /// Registers a new tool with the manager
    /// </summary>
    /// <param name="tool">The tool to register</param>
    void RegisterTool(ILPDFTool tool);

    /// <summary>
    /// Unregisters a tool from the manager
    /// </summary>
    /// <param name="tool">The tool to unregister</param>
    void UnregisterTool(ILPDFTool tool);

    /// <summary>
    /// Gets a tool by its type
    /// </summary>
    /// <typeparam name="T">The type of tool to retrieve</typeparam>
    /// <returns>The tool instance, or null if not found</returns>
    T? GetTool<T>() where T : class, ILPDFTool;
}

/// <summary>
/// Defines the interface for a PDF tool
/// </summary>
public interface ILPDFTool
{
    /// <summary>
    /// Gets the unique identifier for this tool
    /// </summary>
    string Id { get; }

    /// <summary>
    /// Gets the display name of the tool
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Gets the description of what this tool does
    /// </summary>
    string Description { get; }

    /// <summary>
    /// Gets the cursor type to display when this tool is active
    /// </summary>
    string CursorType { get; }

    /// <summary>
    /// Called when the tool is activated
    /// </summary>
    void OnActivated();

    /// <summary>
    /// Called when the tool is deactivated
    /// </summary>
    void OnDeactivated();

    /// <summary>
    /// Handles mouse button down events
    /// </summary>
    /// <param name="sender">The event sender</param>
    /// <param name="x">Mouse X coordinate</param>
    /// <param name="y">Mouse Y coordinate</param>
    /// <param name="button">Mouse button pressed</param>
    void OnMouseDown(object? sender, int x, int y, int button);

    /// <summary>
    /// Handles mouse button up events
    /// </summary>
    /// <param name="sender">The event sender</param>
    /// <param name="x">Mouse X coordinate</param>
    /// <param name="y">Mouse Y coordinate</param>
    /// <param name="button">Mouse button released</param>
    void OnMouseUp(object? sender, int x, int y, int button);

    /// <summary>
    /// Handles mouse move events
    /// </summary>
    /// <param name="sender">The event sender</param>
    /// <param name="x">Mouse X coordinate</param>
    /// <param name="y">Mouse Y coordinate</param>
    void OnMouseMove(object? sender, int x, int y);
}
