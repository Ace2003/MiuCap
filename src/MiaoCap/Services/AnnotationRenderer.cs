using System.Drawing;
using System.Drawing.Drawing2D;
using MiaoCap.Core.Annotation;

namespace MiaoCap.Services;

public static class AnnotationRenderer
{
    public static void Draw(Graphics graphics, IEnumerable<AnnotationShape> shapes, float scaleX = 1f, float scaleY = 1f)
    {
        ArgumentNullException.ThrowIfNull(graphics);
        var previousSmoothing = graphics.SmoothingMode;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        try
        {
            foreach (var shape in shapes)
            {
                switch (shape)
                {
                    case ArrowShape arrow:
                        DrawArrow(graphics, arrow, scaleX, scaleY);
                        break;
                    case LineShape line:
                        DrawLine(graphics, line, scaleX, scaleY);
                        break;
                    case RectangleShape rectangle:
                        DrawRectangle(graphics, rectangle, scaleX, scaleY);
                        break;
                    case TextShape text:
                        DrawText(graphics, text, scaleX, scaleY);
                        break;
                    case PenShape pen:
                        DrawPen(graphics, pen, scaleX, scaleY);
                        break;
                    case OcclusionShape occlusion:
                        DrawOcclusion(graphics, occlusion, scaleX, scaleY);
                        break;
                }
            }
        }
        finally
        {
            graphics.SmoothingMode = previousSmoothing;
        }
    }

    private static void DrawArrow(Graphics graphics, ArrowShape arrow, float scaleX, float scaleY)
    {
        var start = Transform(arrow.Start, scaleX, scaleY);
        var end = Transform(arrow.End, scaleX, scaleY);
        using var pen = CreatePen(arrow.Color, arrow.Thickness * scaleY);
        graphics.DrawLine(pen, start, end);

        var angle = Math.Atan2(end.Y - start.Y, end.X - start.X);
        var length = Math.Max(8f, arrow.Thickness * 4f * scaleY);
        var spread = Math.PI / 6;
        var left = new PointF(
            end.X - (float)(length * Math.Cos(angle - spread)),
            end.Y - (float)(length * Math.Sin(angle - spread)));
        var right = new PointF(
            end.X - (float)(length * Math.Cos(angle + spread)),
            end.Y - (float)(length * Math.Sin(angle + spread)));
        graphics.DrawLine(pen, end, left);
        graphics.DrawLine(pen, end, right);
    }

    private static void DrawLine(Graphics graphics, LineShape line, float scaleX, float scaleY)
    {
        var start = Transform(line.Start, scaleX, scaleY);
        var end = Transform(line.End, scaleX, scaleY);
        using var pen = CreatePen(line.Color, line.Thickness * scaleY);
        graphics.DrawLine(pen, start, end);
    }

    private static void DrawRectangle(Graphics graphics, RectangleShape rectangle, float scaleX, float scaleY)
    {
        var x = rectangle.X * scaleX;
        var y = rectangle.Y * scaleY;
        var width = rectangle.Width * scaleX;
        var height = rectangle.Height * scaleY;
        using var pen = CreatePen(rectangle.Color, rectangle.Thickness * scaleY);
        graphics.DrawRectangle(pen, x, y, width, height);
    }

    private static void DrawText(Graphics graphics, TextShape text, float scaleX, float scaleY)
    {
        var position = Transform(text.Position, scaleX, scaleY);
        using var brush = new SolidBrush(ParseColor(text.Color));
        using var font = new Font("Segoe UI", Math.Max(8f, text.FontSize * scaleY), GraphicsUnit.Pixel);
        graphics.DrawString(text.Text, font, brush, position);
    }

    private static void DrawPen(Graphics graphics, PenShape pen, float scaleX, float scaleY)
    {
        if (pen.Points.Count == 0)
        {
            return;
        }

        using var drawingPen = CreatePen(pen.Color, pen.Thickness * scaleY);
        if (pen.Points.Count == 1)
        {
            var point = Transform(pen.Points[0], scaleX, scaleY);
            var radius = Math.Max(1f, pen.Thickness * scaleY / 2f);
            using var brush = new SolidBrush(ParseColor(pen.Color));
            graphics.FillEllipse(brush, point.X - radius, point.Y - radius, radius * 2, radius * 2);
            return;
        }

        var points = pen.Points.Select(point => Transform(point, scaleX, scaleY)).ToArray();
        graphics.DrawLines(drawingPen, points);
    }

    private static void DrawOcclusion(Graphics graphics, OcclusionShape occlusion, float scaleX, float scaleY)
    {
        var color = ParseColor(occlusion.Color);
        using var brush = new SolidBrush(Color.FromArgb(255, color.R, color.G, color.B));
        graphics.FillRectangle(
            brush,
            occlusion.X * scaleX,
            occlusion.Y * scaleY,
            occlusion.Width * scaleX,
            occlusion.Height * scaleY);
    }

    private static Pen CreatePen(string color, float width)
    {
        var pen = new Pen(ParseColor(color), Math.Max(1f, width))
        {
            LineJoin = LineJoin.Round,
            StartCap = LineCap.Round,
            EndCap = LineCap.Round
        };
        return pen;
    }

    private static PointF Transform(AnnotationPoint point, float scaleX, float scaleY) =>
        new(point.X * scaleX, point.Y * scaleY);

    private static Color ParseColor(string value)
    {
        try
        {
            return ColorTranslator.FromHtml(value);
        }
        catch
        {
            return Color.Black;
        }
    }
}
