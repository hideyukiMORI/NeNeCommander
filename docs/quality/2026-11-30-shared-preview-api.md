# Shared preview API feasibility — November 30, 2026

Status: read-only primary-source research plus synthetic BCL behavior; no content
provider, BOM detector, image decoder, native preview or production activation.
Issue536 shares this boundary with533/534. Proposed ADR0097 remains unaccepted.

## Strict text decoding and truncation

Microsoft documents that Decoder preserves state between Convert calls, flush marks
the final input and fallback controls incomplete units. A strict UTF8Encoding can
reject invalid byte sequences. These are API facts, not proof of a whole-file read.
Sources: [Decoder.Convert](https://learn.microsoft.com/dotnet/api/system.text.decoder.convert),
[UTF8Encoding construction](https://learn.microsoft.com/en-us/dotnet/api/system.text.utf8encoding.-ctor?view=net-10.0).

The pinned-runtime source28/run29 probe tests UTF-8, UTF-16LE and UTF-16BE over236
split positions in nine synthetic strings per encoding. Every split reconstructs the
same string after the second, final block. There are113 incomplete prefixes; all113
report completed=true for the first flush=false call even though strict EOF decoding
of that prefix rejects it. Eleven malformed/incomplete EOF cases are rejected.
The BOM-emission option exposes a separate preamble and does not prefix GetBytes.
Overall835 checks pass; restore/build/run exit0, build0warnings/errors.

Engineering inference: the provider must return an explicit actual-EOF versus
byte-limit-truncation fact. Convert's completed or bytesUsed cannot supply it. At a
byte cap, show truncation and omit any buffered incomplete scalar; at actual EOF,
flush under strict fallback and report malformed input. Do not label the unobserved
remainder valid. Short input, BOM recognition, supported encodings, NUL/control/binary
classification, character/line caps and native read/identity races remain unimplemented.
This probe does not select final product encodings or numerical limits.

Exact command:
`pwsh -NoProfile -File D:/NeNeCommander/evidence/search-design-20261130/run-text-decoder-29.ps1`.
prepared28 hashes, source28, stages29 arguments/times/exits and original result/stderr
are retained there. Output is D:/NeNeCommander/outputs/search-design-20261130/text-decoder-28.
No file content, filesystem fixture, product test/build or CI was accessed by the probe.

## Explicit image-codec selection

The Windows BitmapDecoder overload accepting a codec GUID and an IRandomAccessStream
bypasses automatic codec selection. Built-in decoder IDs are exposed by BitmapDecoder;
this permits a future format allowlist without enumerating installed codecs or loading
a URI. It does not itself establish parser safety or memory bounds.
Sources: [CreateAsync overloads](https://learn.microsoft.com/en-us/uwp/api/windows.graphics.imaging.bitmapdecoder.createasync?view=winrt-26100),
[BitmapDecoder members](https://learn.microsoft.com/en-us/uwp/api/windows.graphics.imaging.bitmapdecoder?view=winrt-26100).

GetPixelDataAsync accepts explicit pixel/alpha/transform/orientation/color parameters.
The default overload applies EXIF orientation; oriented width/height describe the
post-orientation frame. Engineering inference: checked size calculations and any
scaling/clip coordinates must agree with that orientation choice, not blindly multiply
raw dimensions for the final buffer. A transform is not a guaranteed peak allocation
limit for the native codec. Sources: [pixel retrieval](https://learn.microsoft.com/en-us/uwp/api/windows.graphics.imaging.bitmapdecoder.getpixeldataasync?view=winrt-26100),
[EXIF orientation](https://learn.microsoft.com/en-us/uwp/api/windows.graphics.imaging.exiforientationmode?view=winrt-26100).

The repository Infrastructure/App target already names Windows SDK26100, but no new
WinRT call, codec creation, image allocation or native rendering ran. Before accepting
a format/API choice, measure bounded valid/malformed/oversized fixtures, resource
release and actual supported-platform behavior. There is no third-party dependency,
codec installation, external-content request, renderer or visual acceptance here.
