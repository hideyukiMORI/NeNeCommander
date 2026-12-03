using System;

namespace NeNeCommander.Application.Preview;

internal static class PreviewTextValidation
{
    internal static void RequireSyntax(string text)
    {
        for (int index = 0; index < text.Length; index++)
        {
            char value = text[index];
            if (char.IsHighSurrogate(value))
            {
                index++;
                if (index >= text.Length || !char.IsLowSurrogate(text[index]))
                {
                    throw new ArgumentException("Display text contains an incomplete scalar.", nameof(text));
                }
            }
            else if (char.IsLowSurrogate(value) || IsForbiddenControl(value))
            {
                throw new ArgumentException("Display text contains an invalid scalar or control.", nameof(text));
            }
        }
    }
    internal static void RequireCompatible(ContentPreviewObservation observation, ContentPreviewText content)
    {
        TextPreviewLimits limits = observation.Policy.Text;
        string text = content.Text;
        long lines = CountLines(text);
        if (text.Length > limits.MaximumCharacters || lines > limits.MaximumLines)
        {
            throw new ArgumentException("Text exceeds its admitted read or display policy.", nameof(content));
        }
        if (content.DisplayEnd is TextPreviewDisplayEndCharacters && text.Length < limits.MaximumCharacters - 1)
        {
            throw new ArgumentException("Character-limited display did not reach its scalar-safe boundary.", nameof(content));
        }
        if (content.DisplayEnd is TextPreviewDisplayEndLines && (lines != limits.MaximumLines || text.Length >= limits.MaximumCharacters))
        {
            throw new ArgumentException("Line-limited display did not reach its line boundary.", nameof(content));
        }
        PreviewTextInputCompatibility.Require(observation, content);
    }
    private static bool IsForbiddenControl(char value)
    {
        return value is (< (char)0x20 and not ('\t' or '\r' or '\n')) or
            (>= (char)0x7F and <= (char)0x9F and not '\u0085');
    }
    private static long CountLines(string text)
    {
        long lines = 1;
        for (int index = 0; index < text.Length; index++)
        {
            char value = text[index];
            if (value == '\r' && index + 1 < text.Length && text[index + 1] == '\n')
            {
                index++;
            }
            if (value is '\r' or '\n' or '\u0085' or '\u2028' or '\u2029')
            {
                lines++;
            }
        }
        return lines;
    }
}
