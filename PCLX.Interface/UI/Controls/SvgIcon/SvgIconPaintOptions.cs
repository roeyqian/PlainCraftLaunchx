using System.Windows.Media;

namespace PCLX.Interface.UI.Controls.SvgIcon;

internal readonly record struct SvgIconPaintOptions(
    Brush IconBrush,
    double StrokeThickness,
    bool UseOriginalColor);