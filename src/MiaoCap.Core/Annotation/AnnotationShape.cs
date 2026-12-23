namespace MiaoCap.Core.Annotation;

public abstract record AnnotationShape(AnnotationTool Tool, string Color, float Thickness);

public sealed record ArrowShape(
    AnnotationPoint Start,
    AnnotationPoint End,
    string Color,
    float Thickness) : AnnotationShape(AnnotationTool.Arrow, Color, Thickness);

public sealed record LineShape(
    AnnotationPoint Start,
    AnnotationPoint End,
    string Color,
    float Thickness) : AnnotationShape(AnnotationTool.Line, Color, Thickness);

public sealed record RectangleShape(
    float X,
    float Y,
    float Width,
    float Height,
    string Color,
    float Thickness) : AnnotationShape(AnnotationTool.Rectangle, Color, Thickness);

public sealed record TextShape(
    AnnotationPoint Position,
    string Text,
    string Color,
    float FontSize) : AnnotationShape(AnnotationTool.Text, Color, 1);

public sealed record PenShape : AnnotationShape
{
    public PenShape(IEnumerable<AnnotationPoint> points, string color, float thickness)
        : base(AnnotationTool.Pen, color, thickness)
    {
        Points = points.ToArray();
    }

    public IReadOnlyList<AnnotationPoint> Points { get; }
}

public sealed record OcclusionShape(
    float X,
    float Y,
    float Width,
    float Height,
    string Color) : AnnotationShape(AnnotationTool.Occlusion, Color, 0);
