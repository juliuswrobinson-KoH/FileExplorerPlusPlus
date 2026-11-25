using Windows.Foundation;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace UI.Controls;

public sealed class WrapPanel : Panel
{
    private const double ItemSpacing = 4;

    protected override Size MeasureOverride(Size availableSize)
    {
        var maxWidth = availableSize.Width;
        var isWidthUnbounded = double.IsInfinity(maxWidth);
        var x = 0d;
        var y = 0d;
        var rowHeight = 0d;
        var usedWidth = 0d;

        foreach (var child in Children)
        {
            child.Measure(new Size(maxWidth, double.PositiveInfinity));
            var desiredSize = child.DesiredSize;
            if (!isWidthUnbounded && x > 0 && x + desiredSize.Width > maxWidth)
            {
                y += rowHeight + ItemSpacing;
                x = 0;
                rowHeight = 0;
            }

            x += desiredSize.Width + ItemSpacing;
            usedWidth = Math.Max(usedWidth, x - ItemSpacing);
            rowHeight = Math.Max(rowHeight, desiredSize.Height);
        }

        var height = Children.Count == 0 ? 0 : y + rowHeight;
        return new Size(isWidthUnbounded ? usedWidth : Math.Min(maxWidth, usedWidth), height);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var x = 0d;
        var y = 0d;
        var rowHeight = 0d;

        foreach (var child in Children)
        {
            var desiredSize = child.DesiredSize;
            if (x > 0 && x + desiredSize.Width > finalSize.Width)
            {
                y += rowHeight + ItemSpacing;
                x = 0;
                rowHeight = 0;
            }

            child.Arrange(new Rect(x, y, desiredSize.Width, desiredSize.Height));
            x += desiredSize.Width + ItemSpacing;
            rowHeight = Math.Max(rowHeight, desiredSize.Height);
        }

        return finalSize;
    }
}
