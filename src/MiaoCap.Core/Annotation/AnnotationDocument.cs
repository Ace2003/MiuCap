namespace MiaoCap.Core.Annotation;

public sealed class AnnotationDocument
{
    private readonly object _sync = new();
    private readonly List<AnnotationShape> _shapes = new();

    public int Count
    {
        get
        {
            lock (_sync)
            {
                return _shapes.Count;
            }
        }
    }

    public void Add(AnnotationShape shape)
    {
        ArgumentNullException.ThrowIfNull(shape);
        lock (_sync)
        {
            _shapes.Add(shape);
        }
    }

    public AnnotationShape? Undo()
    {
        lock (_sync)
        {
            if (_shapes.Count == 0)
            {
                return null;
            }

            var index = _shapes.Count - 1;
            var shape = _shapes[index];
            _shapes.RemoveAt(index);
            return shape;
        }
    }

    public void Clear()
    {
        lock (_sync)
        {
            _shapes.Clear();
        }
    }

    public AnnotationShape[] Snapshot()
    {
        lock (_sync)
        {
            return _shapes.ToArray();
        }
    }
}
