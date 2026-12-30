# Shared preview API feasibility — November 30, 2026

Status: primary-source research, synthetic BCL behavior and a tiny in-memory native
codec probe. No content provider, BOM detector, on-screen preview or production activation.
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

The initial API research executed no native calls. The repository Infrastructure/App
target already names Windows SDK26100; the subsequent33/34 probe below uses the already
cached10.0.26100.57 platform package and no new repository dependency. Before accepting
a format/API choice, broader bounded malformed/oversized fixture, resource lifetime
and supported-platform proof remain required. No codec installation, external-content
request, on-screen renderer or visual acceptance is present.

## Tiny native codec observation — November 30, 10:48 JST

Immutable source33/run34 uses authored PNG bytes held in memory, with explicit built-in
PNG decoder selection, no path/URI, and a pre-pixel check requiring the exact fixture
dimensions and at most16 pixels. The valid1x1,2x3 and4x2 images reproduce their authored
RGBA pixels exactly. The2x3 sample is91 bytes; its prefixes0through90 produce42 rejections
and49 decoded results. The first accepted prefix is42 bytes. Prefixes42through69
(28 cases) have pixels differing from the full fixture;70through90(21 cases) reproduce
its pixels while still lacking the full encoded file. An altered IHDR CRC also decodes
with exact pixels. Invalid signature and the explicit JPEG codec applied to PNG reject.

These are retained observations of native recovery behavior, not a failing product
suite concealed by a retry. The probe intentionally records outcomes for altered
inputs and asserts exact bytes only for authored complete fixtures. All116 asserted
conditions pass. Restore/build/run exit0, build0warnings/errors. Read-only35 independently
aggregates the original JSON and records its hash and final probe DLL hash.

Design consequence: never feed a byte-cap-truncated image to this decoder as a complete
preview, and never equate decoder success with complete/valid source-image integrity.
The accepted format contract must choose and prove any stricter container validation
or explicitly qualified recovery behavior. No custom format validator or recovery
policy is implemented by this probe; ordinary viewer behavior is not assumed.

All97 created in-memory streams and3 SoftwareBitmap instances reach their explicit
finally disposal. The actual projected BitmapDecoder and PixelDataProvider types do
not implement IDisposable; SoftwareBitmap does. Counters therefore do not prove native
COM release, peak/retained memory or absence of a decoder-resource leak. Native lifetime
and bounded repeated-selection memory remain unaccepted. Wrong-codec rejection writes
`Not a JPEG file: starts with 0x89 0x50` to stderr; production diagnostic/privacy behavior
must be assessed with synthetic inputs before accepting the decoder. No private image
or filename was present in the probe.

Exact command:
`pwsh -NoProfile -File D:/NeNeCommander/evidence/search-design-20261130/run-image-api-34.ps1`.
Original source33/prepared hashes, stages34 arguments/times/exits, stdout/stderr and
observations35 remain under that evidence root. Output remains at
D:/NeNeCommander/outputs/search-design-20261130/image-api-33. The initial optional
CsWinRT-cache path did not exist; the framework reference restored offline from the
existing Windows SDK package instead. No package install or product files changed.
There is still no large-image/header-bomb, EXIF/color/alpha matrix, real file/provider,
cancellation/shutdown, process-memory or native on-screen display proof.
## Explicit WIC reference ownership — November 30, 11:00 JST

A separate immutable source39/run40 probe uses the existing repository pattern of
GeneratedComInterface, UniqueComInterfaceMarshaller and ComObject.FinalRelease with
explicit PNG1 and PNG2 classes. It replaces no production API. Microsoft documents
that the unique marshaller requests a unique wrapper and FinalRelease releases that
wrapper's owned references; the call has no effect for a non-unique wrapper.
Sources: [unique marshaller](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.interopservices.marshalling.uniquecominterfacemarshaller-1?view=net-10.0),
[FinalRelease](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.interopservices.marshalling.comobject.finalrelease?view=net-10.0),
[WIC decoder interface](https://learn.microsoft.com/en-us/windows/win32/api/wincodec/nn-wincodec-iwicbitmapdecoder).
Installed SDK wincodec.h GUIDs, slot order and widths, including frame inheritance,
are retained by header hash and independently reviewed. Unused COM members are not
validated by execution.

All 202 attempts finish with 1,174 asserted conditions. There are 514 wrapper
acquisitions and 514 completed FinalRelease calls; frame, decoder and stream unwind
in reverse order. Each of the two classes has six controlled managed exception points
after acquisition/processing. These prove that particular finally path, not native
API failure injection, marshaller/OOM failure, FinalRelease failure or real cancellation.
Native malformed-prefix rejections also unwind. These counters are not native reference
counts or measurements of internal retained/peak allocation and do not prove no leak.

Both classes decode the three complete tiny fixtures exactly. For each 91-byte PNG,
42 prefixes reject, 28 decode different pixels and 21 decode exact pixels; altered
IHDR CRC also decodes exact pixels. The caller limits allocation to the expected tiny
width/height and at most 16 pixels. No arbitrary-image, transparency/color/orientation,
large header, multi-frame, multithread, provider, native display or shutdown proof is
claimed. Empty stderr in this probe does not erase the earlier wrong-codec diagnostic
or establish a general diagnostic/privacy contract.

Restore/build/run each exit 0; build has 0 warnings/errors. Exact command:
`pwsh -NoProfile -File D:/NeNeCommander/evidence/search-design-20261130/run-wic-owner-40.ps1`.
Original source39/prepared39/stages40/result40/stderr40 remain immutable. Readback41
matches all six source/config hashes and independently aggregates the original result.
Review42 requires no correction within these explicit limits. Output is retained at
D:/NeNeCommander/outputs/search-design-20261130/wic-owner-39. No product build/test,
package addition or remote write occurred.

Engineering inference: explicit WIC unique-reference ownership is a feasible candidate
for a deterministic caller lifetime and should be considered before relying on opaque
WinRT decoder collection. It does not yet select the production codec, prove native
memory limits or provide image integrity validation. The proposed ADR still requires
one selected production mechanism, supported formats/recovery policy, bounds and native
lifecycle/fault/provider acceptance; these experiments are alternatives, not two routes.
