using System.Xml.Linq;

namespace CargoPlan.App.Tests;

/// <summary>
/// The mark of VR edit (K15, D132) in the overlay's XAML: a frame on top of everything while VR edit is on, so a key out
/// of step with the mobiGlas shows in flight. It takes no clicks: the overlay's own hit test stays as it is.
/// </summary>
public class OverlayVrEditXamlTests
{
    private const string ResourceName = "xaml/OverlayWindow.xaml";

    private static readonly XNamespace X = "http://schemas.microsoft.com/winfx/2006/xaml";

    private static XElement Root()
    {
        using var stream = typeof(OverlayVrEditXamlTests).Assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException($"Test resource '{ResourceName}' not found.");
        return XDocument.Load(stream).Root!;
    }

    [Fact]
    public void A_frame_marks_vr_edit_on_top_of_the_overlay_and_takes_no_clicks()
    {
        var content = Root().Elements().Single(e => !e.Name.LocalName.Contains('.', StringComparison.Ordinal));
        content.Name.LocalName.Should().Be("Grid");

        var frame = content.Elements().Last();
        ((string?)frame.Attribute(X + "Name")).Should().Be("VrEditFrame");
        ((string?)frame.Attribute("BorderBrush")).Should().Be("{StaticResource VrEditBrush}");
        ((string?)frame.Attribute("IsHitTestVisible")).Should().Be("False");
        ((string?)frame.Attribute("Visibility")).Should().Be(
            "{Binding IsVrEditing, Converter={StaticResource BooleanToVisibilityConverter}}");
    }
}
