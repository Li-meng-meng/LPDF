using LPDF.Core.Interfaces;

namespace LPDF.Tools;

/// <summary>
/// Manages undo and redo operations for PDF editing
/// </summary>
public class PDFUndoManager
{
    private readonly Stack<IUndoableOperation> _undoStack;
    private readonly Stack<IUndoableOperation> _redoStack;
    private readonly int _maxHistorySize;
    private bool _isExecuting;

    /// <summary>
    /// Gets the number of operations in the undo stack
    /// </summary>
    public int UndoCount => _undoStack.Count;

    /// <summary>
    /// Gets the number of operations in the redo stack
    /// </summary>
    public int RedoCount => _redoStack.Count;

    /// <summary>
    /// Gets whether undo is available
    /// </summary>
    public bool CanUndo => _undoStack.Count > 0;

    /// <summary>
    /// Gets whether redo is available
    /// </summary>
    public bool CanRedo => _redoStack.Count > 0;

    /// <summary>
    /// Event raised when the undo/redo state changes
    /// </summary>
    public event EventHandler<UndoStateChangedEventArgs>? StateChanged;

    /// <summary>
    /// Event raised when an operation is undone
    /// </summary>
    public event EventHandler<UndoOperationEventArgs>? OperationUndone;

    /// <summary>
    /// Event raised when an operation is redone
    /// </summary>
    public event EventHandler<UndoOperationEventArgs>? OperationRedone;

    /// <summary>
    /// Event raised when a new operation is added
    /// </summary>
    public event EventHandler<UndoOperationEventArgs>? OperationAdded;

    /// <summary>
    /// Initializes a new instance of the PDFUndoManager class
    /// </summary>
    /// <param name="maxHistorySize">Maximum number of operations to keep in history</param>
    public PDFUndoManager(int maxHistorySize = 100)
    {
        _maxHistorySize = maxHistorySize;
        _undoStack = new Stack<IUndoableOperation>();
        _redoStack = new Stack<IUndoableOperation>();
    }

    /// <summary>
    /// Executes an operation and adds it to the undo stack
    /// </summary>
    /// <param name="operation">The operation to execute</param>
    public async Task ExecuteAsync(IUndoableOperation operation)
    {
        if (operation == null)
            throw new ArgumentNullException(nameof(operation));

        if (_isExecuting)
            throw new InvalidOperationException("Cannot execute operation while another is in progress");

        try
        {
            _isExecuting = true;

            // Execute the operation
            await operation.ExecuteAsync();

            // Add to undo stack
            _undoStack.Push(operation);

            // Clear redo stack when new operation is executed
            _redoStack.Clear();

            // Limit undo stack size
            while (_undoStack.Count > _maxHistorySize)
            {
                _undoStack.Pop();
            }

            OnOperationAdded(new UndoOperationEventArgs(operation));
            OnStateChanged(new UndoStateChangedEventArgs(CanUndo, CanRedo));
        }
        finally
        {
            _isExecuting = false;
        }
    }

    /// <summary>
    /// Undoes the last operation
    /// </summary>
    /// <returns>True if an operation was undone</returns>
    public async Task<bool> UndoAsync()
    {
        if (!CanUndo || _isExecuting)
            return false;

        try
        {
            _isExecuting = true;

            var operation = _undoStack.Pop();
            await operation.UndoAsync();

            _redoStack.Push(operation);

            OnOperationUndone(new UndoOperationEventArgs(operation));
            OnStateChanged(new UndoStateChangedEventArgs(CanUndo, CanRedo));

            return true;
        }
        finally
        {
            _isExecuting = false;
        }
    }

    /// <summary>
    /// Redoes the last undone operation
    /// </summary>
    /// <returns>True if an operation was redone</returns>
    public async Task<bool> RedoAsync()
    {
        if (!CanRedo || _isExecuting)
            return false;

        try
        {
            _isExecuting = true;

            var operation = _redoStack.Pop();
            await operation.RedoAsync();

            _undoStack.Push(operation);

            OnOperationRedone(new UndoOperationEventArgs(operation));
            OnStateChanged(new UndoStateChangedEventArgs(CanUndo, CanRedo));

            return true;
        }
        finally
        {
            _isExecuting = false;
        }
    }

    /// <summary>
    /// Clears all undo and redo history
    /// </summary>
    public void Clear()
    {
        _undoStack.Clear();
        _redoStack.Clear();

        OnStateChanged(new UndoStateChangedEventArgs(CanUndo, CanRedo));
    }

    /// <summary>
    /// Gets the description of the next undo operation
    /// </summary>
    /// <returns>The description, or null if no undo is available</returns>
    public string? GetNextUndoDescription()
    {
        return CanUndo ? _undoStack.Peek().Description : null;
    }

    /// <summary>
    /// Gets the description of the next redo operation
    /// </summary>
    /// <returns>The description, or null if no redo is available</returns>
    public string? GetNextRedoDescription()
    {
        return CanRedo ? _redoStack.Peek().Description : null;
    }

    /// <summary>
    /// Raises the StateChanged event
    /// </summary>
    protected virtual void OnStateChanged(UndoStateChangedEventArgs e)
    {
        StateChanged?.Invoke(this, e);
    }

    /// <summary>
    /// Raises the OperationUndone event
    /// </summary>
    protected virtual void OnOperationUndone(UndoOperationEventArgs e)
    {
        OperationUndone?.Invoke(this, e);
    }

    /// <summary>
    /// Raises the OperationRedone event
    /// </summary>
    protected virtual void OnOperationRedone(UndoOperationEventArgs e)
    {
        OperationRedone?.Invoke(this, e);
    }

    /// <summary>
    /// Raises the OperationAdded event
    /// </summary>
    protected virtual void OnOperationAdded(UndoOperationEventArgs e)
    {
        OperationAdded?.Invoke(this, e);
    }
}

/// <summary>
/// Interface for undoable operations
/// </summary>
public interface IUndoableOperation
{
    /// <summary>
    /// Gets a description of the operation
    /// </summary>
    string Description { get; }

    /// <summary>
    /// Executes the operation
    /// </summary>
    Task ExecuteAsync();

    /// <summary>
    /// Undoes the operation
    /// </summary>
    Task UndoAsync();

    /// <summary>
    /// Redoes the operation
    /// </summary>
    Task RedoAsync();
}

/// <summary>
/// Event arguments for undo state changes
/// </summary>
public class UndoStateChangedEventArgs : EventArgs
{
    /// <summary>
    /// Gets whether undo is available
    /// </summary>
    public bool CanUndo { get; }

    /// <summary>
    /// Gets whether redo is available
    /// </summary>
    public bool CanRedo { get; }

    /// <summary>
    /// Initializes a new instance of the UndoStateChangedEventArgs class
    /// </summary>
    /// <param name="canUndo">Whether undo is available</param>
    /// <param name="canRedo">Whether redo is available</param>
    public UndoStateChangedEventArgs(bool canUndo, bool canRedo)
    {
        CanUndo = canUndo;
        CanRedo = canRedo;
    }
}

/// <summary>
/// Event arguments for undo operations
/// </summary>
public class UndoOperationEventArgs : EventArgs
{
    /// <summary>
    /// Gets the operation that was performed
    /// </summary>
    public IUndoableOperation Operation { get; }

    /// <summary>
    /// Initializes a new instance of the UndoOperationEventArgs class
    /// </summary>
    /// <param name="operation">The operation</param>
    public UndoOperationEventArgs(IUndoableOperation operation)
    {
        Operation = operation;
    }
}
