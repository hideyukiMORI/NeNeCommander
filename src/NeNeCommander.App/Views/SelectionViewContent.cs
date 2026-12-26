using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace NeNeCommander.App.Views;

// Both surfaces instantiate the same content template and share one image attachment owner.
internal sealed class SelectionViewContent
{
    private readonly DataTemplate _template;
    private readonly SelectionPreviewAttachment _attachment;

    internal SelectionViewContent(ViewTextResources resources, DataTemplate template, Image image)
    {
        Text = resources;
        _template = template;
        _attachment = new SelectionPreviewAttachment(image);
    }

    internal ViewTextResources Text { get; }

    internal SelectionPreviewView CreatePreview(ContentControl host)
    {
        Grid root = (Grid)_template.LoadContent();
        host.Content = root;
        return new SelectionPreviewView(root, Text, _attachment);
    }
}
