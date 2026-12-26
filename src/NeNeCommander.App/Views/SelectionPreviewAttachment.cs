using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

namespace NeNeCommander.App.Views;

// One native parent owns the shared image; old surfaces cannot detach a replacement.
internal sealed class SelectionPreviewAttachment
{
    private readonly Image _image;
    private ContentControl? _host;

    internal SelectionPreviewAttachment(Image image)
    {
        _image = image;
        _image.Stretch = Stretch.Uniform;
    }

    internal void Attach(ContentControl host)
    {
        if (ReferenceEquals(_host, host))
        {
            return;
        }
        if (_host is ContentControl previous)
        {
            Detach(previous);
        }
        _host = host;
        host.Content = _image;
    }

    internal void Detach(ContentControl expected)
    {
        if (ReferenceEquals(_host, expected))
        {
            _host = null;
            if (ReferenceEquals(expected.Content, _image))
            {
                expected.Content = null;
            }
        }
    }
}
