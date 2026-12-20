using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PCLX.Interface.UI.Controls;

namespace PCLX.Core.Test.UI;

[TestClass]
public class BlurBorderRenderTest
{
    private sealed class CountingBlurBorder : BlurBorder
    {
        public int RenderCount { get; private set; }

        protected override void OnRender(DrawingContext dc)
        {
            RenderCount++;
            base.OnRender(dc);
        }
    }

    [STATestMethod]
    public void UnrelatedLayoutMustNotRebuildBlurredSidebar()
    {
        var root = new Grid { Width = 300, Height = 200, Background = Brushes.Red };
        var sidebar = new CountingBlurBorder { Width = 200, HorizontalAlignment = HorizontalAlignment.Left };
        root.Children.Add(sidebar);
        using var source = Attach(root);
        Layout(root);
        _ = Sample(root);
        var before = sidebar.RenderCount;

        // LayoutUpdated is shared by the dispatcher, including a tooltip's tree.
        var tooltip = new Border { Child = new TextBlock { Text = "Tooltip" } };
        Layout(tooltip);
        tooltip.Padding = new Thickness(10);
        Layout(tooltip);

        Assert.AreEqual(before, sidebar.RenderCount,
            "A tooltip layout must not replace an unchanged sidebar blur drawing.");
    }

    [STATestMethod]
    public void NativeTooltipPopupMustNotRebuildBlurredSidebar()
    {
        var root = new Grid { Width = 300, Height = 200, Background = Brushes.Red };
        var sidebar = new CountingBlurBorder();
        var target = new Border { Width = 24, Height = 24 };
        root.Children.Add(sidebar);
        root.Children.Add(target);
        using var source = Attach(root);
        Layout(root);
        var expected = Sample(root);
        var before = sidebar.RenderCount;
        var tooltipContent = new Border
        {
            // Exercise a real transparent popup without displaying test UI.
            Opacity = 0, IsHitTestVisible = false,
            Child = new TextBlock { Text = "Tooltip" }
        };
        var popup = new Popup
        {
            AllowsTransparency = true, StaysOpen = true, IsHitTestVisible = false,
            PlacementTarget = target, Placement = PlacementMode.Center,
            VerticalOffset = 35, Child = tooltipContent
        };
        try
        {
            popup.IsOpen = true;
            tooltipContent.UpdateLayout();
            CollectionAssert.AreEqual(expected, Sample(root));
            popup.IsOpen = false;
            root.UpdateLayout();
            Assert.AreEqual(before, sidebar.RenderCount);
        }
        finally
        {
            popup.IsOpen = false;
        }
    }

    [STATestMethod]
    public void ChangingAncestorBackgroundMustStillRefreshBlur()
    {
        var root = new Grid { Width = 300, Height = 200, Background = Brushes.Red };
        var sidebar = new CountingBlurBorder();
        root.Children.Add(sidebar);
        using var source = Attach(root);
        Layout(root);
        var red = Sample(root);
        var before = sidebar.RenderCount;
        root.Background = Brushes.Lime;
        Layout(root);
        var green = Sample(root);

        Assert.IsGreaterThan(before, sidebar.RenderCount);
        Assert.IsGreaterThan(red[0], red[2]);
        Assert.IsGreaterThan(green[2], green[1]);
    }

    [STATestMethod]
    public void NestedToolbarAndSidebarSurviveRepeatedTooltipLayouts()
    {
        var root = new Grid { Width = 300, Height = 200, Background = Brushes.Red };
        var sidebar = new CountingBlurBorder
        {
            Width = 200, HorizontalAlignment = HorizontalAlignment.Left,
            Child = new Border { Background = new SolidColorBrush(Color.FromArgb(180, 32, 32, 32)) }
        };
        root.Children.Add(sidebar);
        var toolbar = new CountingBlurBorder
        {
            Width = 100, Height = 30, Margin = new Thickness(30, 0, 0, 0),
            HorizontalAlignment = HorizontalAlignment.Left,
            Child = new TextBlock { Text = "Buttons" }
        };
        root.Children.Add(toolbar);
        using var source = Attach(root);
        Layout(root);
        var expected = Sample(root);
        var sidebarRenders = sidebar.RenderCount;
        var toolbarRenders = toolbar.RenderCount;

        var tooltip = new Border { Child = new TextBlock { Text = "Tooltip" } };
        for (var i = 0; i < 30; i++)
        {
            tooltip.Padding = new Thickness(i);
            Layout(tooltip);
            CollectionAssert.AreEqual(expected, Sample(root), $"Sidebar changed during tooltip frame {i}.");
        }
        Assert.AreEqual(sidebarRenders, sidebar.RenderCount);
        Assert.AreEqual(toolbarRenders, toolbar.RenderCount);
    }

    [STATestMethod]
    public void LiveWallpaperChangesWithoutRebuildingBlur()
    {
        var root = new Grid { Width = 300, Height = 200 };
        var wallpaper = new Border { Background = Brushes.Red };
        root.Children.Add(wallpaper);
        var sidebar = new CountingBlurBorder();
        root.Children.Add(sidebar);
        using var source = Attach(root);
        Layout(root);
        var red = Sample(root);
        var before = sidebar.RenderCount;
        wallpaper.Background = Brushes.Lime;
        Layout(root);
        var green = Sample(root);

        Assert.AreEqual(before, sidebar.RenderCount);
        Assert.IsGreaterThan(red[0], red[2]);
        Assert.IsGreaterThan(green[2], green[1]);
    }

    [STATestMethod]
    public void MovingAndResizingSidebarRefreshesItsSamplingRegion()
    {
        var root = new Grid { Width = 300, Height = 200 };
        var wallpaper = new Grid();
        wallpaper.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
        wallpaper.ColumnDefinitions.Add(new ColumnDefinition());
        wallpaper.Children.Add(new Border { Background = Brushes.Red });
        var right = new Border { Background = Brushes.Lime };
        Grid.SetColumn(right, 1);
        wallpaper.Children.Add(right);
        root.Children.Add(wallpaper);
        var sidebar = new CountingBlurBorder { Width = 100, HorizontalAlignment = HorizontalAlignment.Left };
        root.Children.Add(sidebar);
        using var source = Attach(root);
        Layout(root);
        var red = Sample(sidebar);
        var before = sidebar.RenderCount;
        sidebar.Margin = new Thickness(160, 0, 0, 0);
        sidebar.Width = 120;
        Layout(root);
        var green = Sample(root, 180);

        Assert.IsGreaterThan(before, sidebar.RenderCount);
        Assert.IsGreaterThan(red[0], red[2]);
        Assert.IsGreaterThan(green[2], green[1]);
    }

    private static void Layout(UIElement element)
    {
        element.Measure(new Size(300, 200));
        element.Arrange(new Rect(0, 0, 300, 200));
        element.UpdateLayout();
    }

    private static HwndSource Attach(Visual root)
    {
        var source = new HwndSource(new HwndSourceParameters("Blur regression test")
        {
            Width = 300, Height = 200,
            PositionX = -32000, PositionY = -32000,
            WindowStyle = unchecked((int)0x80000000)
        }) { RootVisual = root };
        Assert.IsTrue(((UIElement)root).IsVisible, "Tests must exercise visible background sampling.");
        return source;
    }

    private static byte[] Sample(Visual visual, int x = 20)
    {
        var bitmap = new RenderTargetBitmap(300, 200, 96, 96, PixelFormats.Pbgra32);
        bitmap.Render(visual);
        var pixel = new byte[4];
        bitmap.CopyPixels(new Int32Rect(x, 20, 1, 1), pixel, 4, 0);
        return pixel;
    }
}
