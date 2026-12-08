========================================================================
MAINTAINER-README: CodeBrix.Platform.Fonts.NotoCuneiform
Notes for people and agents MAINTAINING this repository — not for
package consumers
========================================================================


PURPOSE AND SCOPE
========================================================================

This repository produces exactly one NuGet package:

  CodeBrix.Platform.Fonts.NotoCuneiform.OflLicenseForever
      built from src/CodeBrix.Platform.Fonts.NotoCuneiform/
      consumer documentation: AGENT-README.txt (repository root)

The package is a font asset carrier: a metadata-only .NET 10 assembly
plus one `.ttf` file, one `.ttf.manifest` and a `.uprimarker` marker.
There is no product source code to maintain — the maintenance surface is
the font file, the manifest and the tests that pin both.

Like its sibling CodeBrix.Platform.Fonts.NotoMusic, it is one of the
family's simplest font packages: no buildTransitive `.targets` file and
no CODEBRIX-DEVELOP.json descriptor (see NOTES for why, and for what
would have to change before adding either).

If you are consuming the package rather than changing this repository,
read AGENT-README.txt instead and stop here.


REPOSITORY LAYOUT
========================================================================

  CodeBrix.Platform.Fonts.NotoCuneiform/
    CodeBrix.Platform.Fonts.NotoCuneiform.slnx
    AGENT-README.txt            (consumer docs; packed into the nupkg)
    MAINTAINER-README.txt       (this file; NOT packed)
    EXTRAS-README.txt           (NOT packed)
    README-INDEX.txt            (NOT packed)
    README.md                   (GitHub + nuget.org; packed)
    global.json                 (pins the .NET SDK feature band and
                                 selects the Microsoft.Testing.Platform
                                 test runner; NOT packed)
    .gitattributes              (LF line endings everywhere except the
                                 licence text; binaries declared; NOT
                                 packed)
    .gitignore                  (NOT packed)
    LICENSE                     (SIL OFL 1.1; Noto Sans Cuneiform
                                 copyright header)
    OFL.txt                     (byte-identical to LICENSE; packed)
    THIRD-PARTY-NOTICES.txt     (packed)
    icon-codebrix-128.png       (packed)
    src/CodeBrix.Platform.Fonts.NotoCuneiform/
      CodeBrix.Platform.Fonts.NotoCuneiform.csproj
      InternalsVisibleTo.cs
      CodeBrix.Platform.Fonts.NotoCuneiform.uprimarker  (empty file)
      Fonts/
        NotoCuneiform.ttf
        NotoCuneiform.ttf.manifest
    tests/CodeBrix.Platform.Fonts.NotoCuneiform.Tests/
      CodeBrix.Platform.Fonts.NotoCuneiform.Tests.csproj
      AssemblyMetadataTests.cs
      ContentFilePresenceTests.cs
      ContentManifestTests.cs
      TestAssetPaths.cs

The `.slnx` carries the two projects plus a "Solution Items" folder
listing .gitattributes, .gitignore, AGENT-README.txt, EXTRAS-README.txt,
global.json, icon-codebrix-128.png, LICENSE, MAINTAINER-README.txt,
OFL.txt, README-INDEX.txt, README.md and THIRD-PARTY-NOTICES.txt.

The `lib/net10.0/CodeBrix.Platform.Fonts.NotoCuneiform/Fonts/` layout
inside the nupkg is load-bearing: the `ms-appx:///` URI consumers
reference resolves relative to the assembly name, so if the assembly is
ever renamed, the packed content folder must be renamed in lockstep and
the manifest URI rewritten.


BUILDING
========================================================================

  dotnet build CodeBrix.Platform.Fonts.NotoCuneiform.slnx

The library csproj sets `GeneratePackageOnBuild=true`, so an ordinary
build also produces a `.nupkg` under
src/CodeBrix.Platform.Fonts.NotoCuneiform/bin/<Configuration>/.

There is no code generation and no native build step. The test csproj
links the `.ttf`, the `.ttf.manifest` and the `.uprimarker` into
TestAssets/ with CopyToOutputDirectory="PreserveNewest"; at about
1.4 MB the copy costs nothing worth noticing.


TESTING
========================================================================

  dotnet test CodeBrix.Platform.Fonts.NotoCuneiform.slnx

THE TEST RUNNER IS Microsoft.Testing.Platform, selected by global.json at
the repository root. The same file also pins the .NET SDK: it names a
.NET 10 SDK with `"rollForward": "latestFeature"` and
`"allowPrerelease": false`, so any installed .NET 10 SDK at or above the
named one is used (the newest such wins), a prerelease SDK never is, and
a newer major SDK installed side by side (for example .NET 11) is not
picked up for this repository. Raise the pinned SDK version when the
family moves its baseline; keep the runner setting as it is:

    "test": { "runner": "Microsoft.Testing.Platform" }

Because the setting lives in global.json rather than in the test csproj,
it applies to every `dotnet test` run anywhere in the repository. Keep the
file committed -- without it `dotnet test` silently falls back to the
older VSTest bridge.

The test project's package references are Microsoft.NET.Test.Sdk,
xunit.v3, xunit.runner.visualstudio and SilverAssertions; there is no
coverage collector.

No opt-in environment variables, no special preparation, no network
access. The suite is pure file/JSON/assembly inspection: xUnit v3 plus
SilverAssertions, with `TestContext.Current.CancellationToken` threaded
through any cancellable call.

What the three test classes pin:

  ContentManifestTests      The manifest deserializes and has a `fonts`
                            array; exactly one entry; weight 400 only;
                            Normal stretch only; upright only; the entry
                            points at the dash-free NotoCuneiform.ttf;
                            every `family_name` rooted at
                            `ms-appx:///CodeBrix.Platform.Fonts.NotoCuneiform/Fonts/`
                            and naming a file that exists; and no foreign
                            family token (Music, RobotoMono, Iosevka,
                            Georgian, Merriweather) copied in from the
                            sibling packages this one was mirrored from,
                            and no "Sans" token left over from the
                            upstream file name. A stray "Noto" token
                            cannot be tested for — it legitimately
                            appears in every path here.
  ContentFilePresenceTests  NotoCuneiform.ttf and its manifest are
                            present; exactly one `.ttf` ships; no
                            dash-bearing file survives; no upstream
                            "Regular" name token survives; `.uprimarker`
                            present and empty; the font is a non-trivial
                            size.
  AssemblyMetadataTests     Assembly loads by name, simple name matches,
                            targets .NET 10, exports no public types.

The test project references the library by ProjectReference, so the
tests run against the freshly built assembly, not a restored package.


PACKAGING AND PUBLISHING
========================================================================

Pack driver: `GeneratePackageOnBuild=true` on the library csproj; there
is no separate pack script in this repository.

Versioning: date-stamped and auto-incrementing, computed in the csproj
from `System.DateTime.UtcNow` as 1.<years-since-2026>.<day-of-year>.
<minute-of-day>. Consequences worth remembering: every build yields a new
version; two builds inside the same UTC minute yield the SAME version, so
never publish two packages from within one minute; and the scheme is not
SemVer, so major/minor say nothing about API compatibility. Re-baseline
by changing `_VersionBaseYear`.

What the csproj packs:

  root of the nupkg   icon-codebrix-128.png, README.md, AGENT-README.txt,
                      THIRD-PARTY-NOTICES.txt, OFL.txt
  lib/net10.0         the assembly and
                      CodeBrix.Platform.Fonts.NotoCuneiform.uprimarker
  lib/net10.0/CodeBrix.Platform.Fonts.NotoCuneiform/Fonts/
                      `Fonts/*.ttf` and `Fonts/*.ttf.manifest`

There is no buildTransitive item group here — this package injects
nothing into a consumer build.

MAINTAINER-README.txt, EXTRAS-README.txt and README-INDEX.txt are
repository-only files: they are NOT packed. AGENT-README.txt is the file
that ships to consumers, so a consumer-facing correction belongs there.

Package metadata that must not drift: `PackageLicenseExpression` is
`OFL-1.1`; `PackageRequireLicenseAcceptance` is true; `PackageId` is
`CodeBrix.Platform.Fonts.NotoCuneiform.OflLicenseForever` while
`AssemblyName` / `RootNamespace` / `Product` / `Title` are
`CodeBrix.Platform.Fonts.NotoCuneiform`.

Ship this package as part of the CodeBrix.Platform family release, not on
its own.


PROVENANCE AND VENDORED SOURCES
========================================================================

Not a port of any upstream packaging project. The csproj, the
`.ttf.manifest`, the `.uprimarker` and all documentation are original
CodeBrix-family files, authored by mirroring the sibling
CodeBrix.Platform.Fonts.NotoMusic package (itself mirrored from
CodeBrix.Platform.Fonts.RobotoMono) — which is why the manifest tests
screen for those packages' family tokens.

The only third-party material is the Noto Sans Cuneiform `.ttf` binary,
redistributed bit-for-bit unmodified. Its provenance and the SIL OFL 1.1
terms are recorded in THIRD-PARTY-NOTICES.txt (binary `.ttf` files
cannot carry an inline provenance comment).

Font source and identity as bundled (read from the font's `name` table,
recorded here so a refresh can be compared against it):

  Family ....... Noto Sans Cuneiform
  Subfamily .... Regular
  Version ...... 2.001; ttfautohint (v1.8.4.7-5d5b)
  Copyright .... Copyright 2022 The Noto Project Authors
  Upstream ..... https://github.com/notofonts/cuneiform
                 (downloaded from Google Fonts)
  Rename ....... NotoSansCuneiform-Regular.ttf -> NotoCuneiform.ttf
                 (file name only; the internal name tables still read
                 "Noto Sans Cuneiform" / "NotoSansCuneiform-Regular")

The file name drops "Sans" as well as the "-Regular" suffix so that the
font file, the assembly and the repository all carry the same
"NotoCuneiform" name.

Noto Sans Cuneiform declares no Reserved Font Name, so SIL OFL 1.1
condition 3 imposes no naming restriction. The bytes are still
redistributed unmodified; renames are fine, byte edits are not.

Refreshing the font — the checklist:

  1. Download from upstream; keep the bytes untouched.
  2. Rename to the dash-free `NotoCuneiform.ttf` (tests assert that no
     dash-bearing file and no "Regular" name token ships, and that the
     manifest carries no "Sans" token).
  3. Leave the manifest at its single Normal/400/Normal entry unless
     upstream actually publishes more faces.
  4. Update THIRD-PARTY-NOTICES.txt with the new version, and the
     upstream version named in AGENT-README.txt's OVERVIEW.
  5. Re-measure the `cmap` and the metrics and update the GLYPH
     COVERAGE, METRICS and SHAPING sections and the quick reference
     card in AGENT-README.txt in the same change.


CODING CONVENTIONS
========================================================================

Standard CodeBrix family conventions apply; the ones that bite here:

  * Target framework: net10.0 only. No multi-targeting.
  * Nullable reference types: OFF (do not set `<Nullable>enable</Nullable>`).
    No `?` annotations on reference types, no `!` null-forgiveness.
    Value-type nullables are fine.
  * No global usings.
  * `<GenerateDocumentationFile>true</GenerateDocumentationFile>` is on;
    every public member of a public type needs an XML doc comment and
    CS1591 is fixed at source, never suppressed. The library currently
    has no public types, so this is trivially satisfied — it stops being
    trivial the moment anyone adds one.
  * No project-level warning suppression (`<NoWarn>`, `<WarningLevel>0`,
    `<TreatWarningsAsErrors>false</>` and friends are forbidden).
  * Tests: xUnit v3 + SilverAssertions, one `<Class>Tests.cs` per subject,
    snake_case test method names, //Arrange //Act //Assert comment
    blocks, `TestContext.Current.CancellationToken` on cancellable calls.
  * Every packaging library ships an InternalsVisibleTo.cs granting its
    `.Tests` assembly access.
  * Line endings are LF everywhere, enforced by the root .gitattributes;
    the `.ttf` and `.png` files are declared binary there. The one
    exception is LICENSE / OFL.txt, which keep the upstream licence's
    CRLF bytes and are marked `-text` so no checkout ever converts them.
  * The whole package — wrapper and font — is SIL OFL 1.1.

For the full list of family conventions see
CODEBRIX_LIBRARY_OBSERVATIONS.txt in the CodeBrix.Library.Dev-private
repository.


NOTES
========================================================================

  * Coverage figures quoted in AGENT-README.txt were measured from the
    bundled font's `cmap`: 1569 codepoints total, 1234 of them cuneiform
    (U+12000..U+12399 = 922, U+12400..U+1246E = 111,
    U+12470..U+12474 = 5, U+12480..U+12543 = 196). Each of the three
    cuneiform blocks is covered across its whole assigned range.
    Re-measure after any font refresh.
  * Metrics quoted in AGENT-README.txt were measured from the same font:
    units per em 1000; hhea ascent 1596, descent -690, line gap 0;
    cuneiform advance widths 416..4637 units, median 1546; 249 cuneiform
    signs wider than 2 em. GSUB features (`ccmp`, `locl`, `ordn`) are
    registered for the `latn` script only; GPOS carries `kern`, `mark`,
    `mkmk`. Re-measure after any font refresh.
  * Why there is no `.targets` file: the prune target in the sibling
    packages removes dash-bearing static font files when
    `SupportsFontManifest` is not `'true'`. This package's only font is
    dash-free, so there would be nothing for such a target to do. If
    upstream ever publishes additional static instances, revisit the
    question then.
  * Why there is no CODEBRIX-DEVELOP.json: the descriptor exists so
    CodeBrix.Develop can offer a font as an application TEXT face in its
    New Application experience. Noto Sans Cuneiform is a script
    companion, so it is deliberately not offered and carries no
    descriptor, no `resourceKey` and no `fallbackFontUris`. Adding one
    would put a cuneiform font in the IDE's text-font picker.
  * `bin/` and `obj/` folders in this working tree may contain stale
    `.nupkg` files from earlier builds; they are not authoritative.
