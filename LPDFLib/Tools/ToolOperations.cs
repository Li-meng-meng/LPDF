using LPDF.Core.Interfaces;

namespace LPDF.Tools;

/// <summary>
/// Example undoable operation for adding annotations
/// </summary>
public class AddAnnotationOperation : IUndoableOperation
{
    private readonly PDFPage _page;
    private readonly PDFAnnotation _annotation;
    private bool _executed;

    /// <inheritdoc/>
    public string Description => $"Add {_annotation.Type} annotation";

    /// <summary>
    /// Gets the annotation that was added
    /// </summary>
    public PDFAnnotation Annotation => _annotation;

    /// <summary>
    /// Initializes a new instance of the AddAnnotationOperation class
    /// </summary>
    /// <param name="page">The page to add the annotation to</param>
    /// <param name="annotation">The annotation to add</param>
    public AddAnnotationOperation(PDFPage page, PDFAnnotation annotation)
    {
        _page = page;
        _annotation = annotation;
    }

    /// <inheritdoc/>
    public async Task ExecuteAsync()
    {
        await Task.Run(() =>
        {
            if (!_executed)
            {
                _page.AddAnnotation(_annotation);
                _executed = true;
            }
        });
    }

    /// <inheritdoc/>
    public async Task UndoAsync()
    {
        await Task.Run(() =>
        {
            if (_executed)
            {
                _page.RemoveAnnotation(_annotation);
                _executed = false;
            }
        });
    }

    /// <inheritdoc/>
    public async Task RedoAsync()
    {
        await ExecuteAsync();
    }
}

/// <summary>
/// Example undoable operation for removing annotations
/// </summary>
public class RemoveAnnotationOperation : IUndoableOperation
{
    private readonly PDFPage _page;
    private readonly PDFAnnotation _annotation;
    private bool _executed;

    /// <inheritdoc/>
    public string Description => $"Remove {_annotation.Type} annotation";

    /// <summary>
    /// Gets the annotation that was removed
    /// </summary>
    public PDFAnnotation Annotation => _annotation;

    /// <summary>
    /// Initializes a new instance of the RemoveAnnotationOperation class
    /// </summary>
    /// <param name="page">The page to remove the annotation from</param>
    /// <param name="annotation">The annotation to remove</param>
    public RemoveAnnotationOperation(PDFPage page, PDFAnnotation annotation)
    {
        _page = page;
        _annotation = annotation;
    }

    /// <inheritdoc/>
    public async Task ExecuteAsync()
    {
        await Task.Run(() =>
        {
            if (!_executed)
            {
                _page.RemoveAnnotation(_annotation);
                _executed = true;
            }
        });
    }

    /// <inheritdoc/>
    public async Task UndoAsync()
    {
        await Task.Run(() =>
        {
            if (_executed)
            {
                _page.AddAnnotation(_annotation);
                _executed = false;
            }
        });
    }

    /// <inheritdoc/>
    public async Task RedoAsync()
    {
        await ExecuteAsync();
    }
}

/// <summary>
/// Example undoable operation for page rotation
/// </summary>
public class RotatePageOperation : IUndoableOperation
{
    private readonly PDFPage _page;
    private readonly int _degrees;
    private int _previousRotation;

    /// <inheritdoc/>
    public string Description => $"Rotate page by {_degrees} degrees";

    /// <summary>
    /// Initializes a new instance of the RotatePageOperation class
    /// </summary>
    /// <param name="page">The page to rotate</param>
    /// <param name="degrees">Degrees to rotate (must be multiple of 90)</param>
    public RotatePageOperation(PDFPage page, int degrees)
    {
        _page = page;
        _degrees = degrees;
    }

    /// <inheritdoc/>
    public async Task ExecuteAsync()
    {
        await Task.Run(() =>
        {
            _previousRotation = _page.Rotation;
            _page.Rotate(_degrees);
        });
    }

    /// <inheritdoc/>
    public async Task UndoAsync()
    {
        await Task.Run(() =>
        {
            var currentRotation = _page.Rotation;
            var totalRotation = (currentRotation - _degrees + 360) % 360;

            // Reset to previous rotation
            while (_page.Rotation != _previousRotation)
            {
                _page.Rotate(-90);
            }
        });
    }

    /// <inheritdoc/>
    public async Task RedoAsync()
    {
        await ExecuteAsync();
    }
}

/// <summary>
/// Composite operation that combines multiple operations
/// </summary>
public class CompositeOperation : IUndoableOperation
{
    private readonly List<IUndoableOperation> _operations;

    /// <inheritdoc/>
    public string Description => $"Composite operation ({_operations.Count} operations)";

    /// <summary>
    /// Gets the child operations
    /// </summary>
    public IReadOnlyList<IUndoableOperation> Operations => _operations.AsReadOnly();

    /// <summary>
    /// Initializes a new instance of the CompositeOperation class
    /// </summary>
    /// <param name="operations">The operations to combine</param>
    public CompositeOperation(params IUndoableOperation[] operations)
    {
        if (operations == null)
            throw new ArgumentNullException(nameof(operations));

        _operations = new List<IUndoableOperation>(operations);
    }

    /// <inheritdoc/>
    public async Task ExecuteAsync()
    {
        foreach (var operation in _operations)
        {
            await operation.ExecuteAsync();
        }
    }

    /// <inheritdoc/>
    public async Task UndoAsync()
    {
        // Undo in reverse order
        for (int i = _operations.Count - 1; i >= 0; i--)
        {
            await _operations[i].UndoAsync();
        }
    }

    /// <inheritdoc/>
    public async Task RedoAsync()
    {
        foreach (var operation in _operations)
        {
            await operation.RedoAsync();
        }
    }
}
