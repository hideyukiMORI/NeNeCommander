using NeNeCommander.Application.Preview;

namespace NeNeCommander.Infrastructure.Windows.Preview;

internal sealed class PreviewTextDisplay
{
    private readonly char[] _output;
    private readonly int _lineLimit;
    private int _length;
    private int _lines = 1;
    private bool _pendingCr;
    internal TextPreviewDisplayEnd End { get; private set; } = TextPreviewDisplayEnd.Full;
    internal string Text => new(_output, 0, _length);

    internal PreviewTextDisplay(int characterLimit, int lineLimit)
    {
        _output = new char[characterLimit];
        _lineLimit = lineLimit;
    }

    internal void Scalar(char first, char second = '\0')
    {
        if (_pendingCr)
        {
            _pendingCr = false;
            if (first == '\n')
            {
                Append('\r', '\n');
                return;
            }

            Append('\r', '\0');
        }

        if (first == '\r')
        {
            _pendingCr = true;
        }
        else
        {
            Append(first, second);
        }
    }

    internal void Finish(ContentPreviewReadEnd end)
    {
        if (_pendingCr && end == ContentPreviewReadEnd.Eof)
        {
            Append('\r', '\0');
        }

        _pendingCr = false;
    }

    private void Append(char first, char second)
    {
        if (End != TextPreviewDisplayEnd.Full)
        {
            return;
        }

        int count = second == '\0' ? 1 : 2;
        bool lineBreak = first is '\r' or '\n' or '\u0085' or '\u2028' or '\u2029';
        if (count > _output.Length - _length)
        {
            End = TextPreviewDisplayEnd.Characters;
            return;
        }

        if (_lineLimit == 0 || (lineBreak && _lines >= _lineLimit))
        {
            End = TextPreviewDisplayEnd.Lines;
            return;
        }

        _output[_length++] = first;
        if (second != '\0')
        {
            _output[_length++] = second;
        }

        if (lineBreak)
        {
            _lines++;
        }
    }
}
