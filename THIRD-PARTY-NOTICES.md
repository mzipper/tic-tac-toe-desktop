# Third-party dependencies

No dependency requires payment to build, run, or distribute this application.
The project's own source license is a separate decision for its owner.

| Component | License / source |
| --- | --- |
| .NET runtime and libraries | [MIT and runtime notices](https://github.com/dotnet/runtime) |
| Avalonia and Fluent theme | [MIT](https://github.com/AvaloniaUI/Avalonia/blob/master/licence.md) |
| Inter font | [SIL Open Font License 1.1](https://github.com/rsms/inter/blob/master/LICENSE.txt) |
| Lucide 0.468.0 icons (native vector adaptations) | [ISC / Feather MIT](licenses/Lucide.txt); [source](https://github.com/lucide-icons/lucide/tree/0.468.0) |
| MicroCom.Runtime | [MIT](https://github.com/kekekeks/MicroCom) |
| Tmds.DBus.Protocol | [MIT](https://github.com/tmds/Tmds.DBus) |
| SkiaSharp / HarfBuzzSharp | [MIT plus bundled native notices](https://github.com/mono/SkiaSharp) |
| ANGLE native binaries | BSD-style and bundled notices in its package |
| xUnit, test runner, Microsoft test SDK | Development/test-only; not included in published game |

The package lock files record exact dependency versions.
`build/ThirdPartyNotices.targets` embeds the resolved packages' license/notice
files and NuGet metadata, the common MIT text, Inter's font license, and Lucide's
notices during builds. Self-contained publishing also embeds the resolved .NET
runtime's notices. **About → Licenses** displays the full supplied text and
copyright declarations offline as selectable, read-only text.

The Windows release is one EXE; no companion notice folder is required.
Some notices cover additional native components; preserve the supplied text in
full when updating dependencies. `scripts/notices.ps1` remains a legacy helper
for exporting loose package notices to a separately specified directory.
