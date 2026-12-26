using System;

namespace NeNeCommander.Infrastructure.Windows.Preview;

internal sealed class PreviewTextScalars
{
    private readonly PreviewTextDisplay _display;
    private char _pendingHigh;
    internal PreviewTextScalars(PreviewTextDisplay display)
    {
        _display = display;
    }

    internal bool ContainsBinary { get; private set; }

    internal void Accept(ReadOnlySpan<char> decoded)
    {
        foreach (char value in decoded)
        {
            Accept(value);
        }
    }

    private void Accept(char value)
    {
        if (_pendingHigh != '\0')
        {
            if (!char.IsLowSurrogate(value))
            {
                throw new InvalidOperationException("Strict decoder emitted an unpaired surrogate.");
            }

            _display.Scalar(_pendingHigh, value);
            _pendingHigh = '\0';
        }
        else if (char.IsHighSurrogate(value))
        {
            _pendingHigh = value;
        }
        else
        {
            AcceptSingle(value);
        }
    }

    private void AcceptSingle(char value)
    {
        if (char.IsLowSurrogate(value))
        {
            throw new InvalidOperationException("Strict decoder emitted a low surrogate.");
        }

        if (value is (< (char)0x20 and not ('\t' or '\r' or '\n')) or (>= (char)0x7f and <= (char)0x9f and not '\u0085'))
        {
            ContainsBinary = true;
        }

        _display.Scalar(value);
    }

    internal void Complete()
    {
        if (_pendingHigh != '\0')
        {
            throw new InvalidOperationException("Strict decoder emitted an incomplete scalar.");
        }
    }
}
