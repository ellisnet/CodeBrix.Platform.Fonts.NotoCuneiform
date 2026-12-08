========================================================================
AGENT-README: CodeBrix.Platform.Fonts.NotoCuneiform
A Guide for AI Coding Agents — CONSUMING the
CodeBrix.Platform.Fonts.NotoCuneiform.OflLicenseForever NuGet package
========================================================================


OVERVIEW
========================================================================

CodeBrix.Platform.Fonts.NotoCuneiform is a redistribution of the Noto
Sans Cuneiform font, packaged as a content-asset NuGet library. It
supplies the font as a build-time content asset for CodeBrix.Platform
applications, and is equally usable as a plain content-files NuGet in
any .NET 10 project that wants the font binary.

Target framework: .NET 10 or later.

Noto Sans Cuneiform is a CUNEIFORM-SCRIPT font, not a general text
face. It carries the signs of the Unicode Cuneiform block, the numeric
signs and word dividers of the Cuneiform Numbers and Punctuation block,
and the Early Dynastic Cuneiform signs — plus a supporting set of Latin
letters, digits and punctuation for labels. Reference it ALONGSIDE one
of the family's text font packages (CodeBrix.Platform.Fonts.OpenSans,
...Roboto, ...RobotoMono, ...Merriweather), never instead of one.

Like its sibling CodeBrix.Platform.Fonts.NotoMusic, this is one of the
family's structurally simplest font packages, because Noto Sans
Cuneiform publishes exactly ONE face upstream: Regular weight, upright,
Normal stretch, static — no variable font, no italics, no other weights.
Where the text-face sibling packages ship a variable font plus a set of
static instances per family, this package ships one `.ttf` (about
1.4 MB) and a one-entry manifest.

The assembly contains no managed code that a consumer calls: it is a
metadata-only .NET 10 DLL whose only purpose is to carry the bundled
font content file. Everything a consumer uses is a file path, not a
type. What ships:

  - 1 `.ttf` font file, `NotoCuneiform.ttf`.
  - 1 `.ttf.manifest` JSON file with a single Normal / 400 / Normal
    entry pointing at that file.
  - A `.uprimarker` file that CodeBrix.Platform build pipelines use to
    discover font asset packages.

Two deliberate STRUCTURAL OMISSIONS relative to the text-face sibling
packages:

  1. NO buildTransitive `.targets` file. The siblings use one to prune
     their dash-bearing static instances at consumer-build time on
     platforms without manifest support. This package's only font is
     dash-free and must always be present, so there is nothing to prune.
     Nothing this package does can remove its font from your build.
  2. NO `CODEBRIX-DEVELOP.json` descriptor. Noto Sans Cuneiform is not
     offered as an application text font in CodeBrix.Develop's "New
     CodeBrix.Platform Application" experience — it is a script
     companion, not a text face — so there is no descriptor to read, no
     `resourceKey` convention and no `fallbackFontUris` list for it.

Provenance: this package is not a port of any upstream packaging
project — the packaging files and documentation are original CodeBrix
work; the only third-party material is the `NotoCuneiform.ttf` binary
(upstream `NotoSansCuneiform-Regular.ttf`, Version 2.001), redistributed
bit-for-bit unmodified with the file RENAMED only, with full attribution
in the THIRD-PARTY-NOTICES.txt that ships inside the package.


INSTALLATION
========================================================================

NuGet package id: CodeBrix.Platform.Fonts.NotoCuneiform.OflLicenseForever

  dotnet add package CodeBrix.Platform.Fonts.NotoCuneiform.OflLicenseForever

NuGet dependencies: NONE. The package has no PackageReference of its
own; it carries one font binary and its manifest.

License: OFL-1.1 (SIL Open Font License 1.1). The whole package —
packaging wrapper and bundled font alike — is published under that one
SPDX expression, and the package sets
`PackageRequireLicenseAcceptance` to true, so restore in an interactive
or license-checking pipeline will require accepting it. `OFL.txt` is
packed at the root of the nupkg. Noto Sans Cuneiform declares NO
Reserved Font Name, so SIL OFL 1.1 condition 3 places no naming
restriction on this redistribution.

The `.OflLicenseForever` suffix exists only on the NuGet package id, for
license disambiguation across the CodeBrix family. The assembly and the
`ms-appx:///` content root are both named
`CodeBrix.Platform.Fonts.NotoCuneiform`, with no suffix.

Requirements and limits:

  * No native libraries, no OS-specific components; the package is
    platform-neutral content.
  * `ms-appx:///` URIs are resolved by the CodeBrix.Platform runtime.
    Outside a CodeBrix.Platform host the URI means nothing; a plain
    .NET 10 app can still open the `.ttf`, but it has to locate the file
    itself under the package's `lib/net10.0/...` folder in the NuGet
    cache.
  * You almost always want a TEXT font package referenced as well —
    this package renders cuneiform signs, not prose.


KEY NAMESPACES / USINGS
========================================================================

There is nothing to `using`. The package exposes no public managed
types, so no namespace import is ever required to consume it.

The identifier that matters is the single content URI, whose root is the
ASSEMBLY name:

  ms-appx:///CodeBrix.Platform.Fonts.NotoCuneiform/Fonts/NotoCuneiform.ttf

That one URI is the entire addressable surface of the package.

Do NOT append a `#FamilyName` fragment to it. CodeBrix.Platform strips
the fragment before resolving the font, so it buys nothing. (Setting
Noto Sans Cuneiform as the default TEXT font would be a mistake anyway
— it is a script companion font.)


FONT INVENTORY
========================================================================

The package ships 1 `.ttf` file plus 1 `.ttf.manifest` file.

  NotoCuneiform.ttf           The single upstream face: Regular,
                              upright, Normal stretch, static. About
                              1.4 MB. Renamed, byte-for-byte, from the
                              upstream file `NotoSansCuneiform-Regular.ttf`
                              (see OVERVIEW for the bundled upstream
                              version).

  NotoCuneiform.ttf.manifest  A JSON object with a `fonts` array holding
                              exactly one entry:

    {
      "font_style":   "Normal",
      "font_weight":  400,
      "font_stretch": "Normal",
      "family_name":  "ms-appx:///CodeBrix.Platform.Fonts.NotoCuneiform/Fonts/NotoCuneiform.ttf"
    }

  `family_name` holds the URI of the font file, not a typographic family
  name — do not be misled by the member name.

THE NO-VARIABLE-FONT QUIRK
------------------------------------------------------------------------

Noto Sans Cuneiform publishes no variable font, so the dash-free
`NotoCuneiform.ttf` (the slot the text-face sibling packages fill with
a variable font) is the static Regular instance itself, and the
manifest's weight-400 entry points at it directly. Consequences for a
consumer:

  1. There is exactly one face. `FontWeight`, `FontStyle` and
     `FontStretch` have nothing else to resolve to; a request for bold
     or italic gets whatever synthesis the platform applies, which on
     wedge-shaped signs looks wrong. Leave those properties alone.
  2. There is no `NotoSansCuneiform-Regular.ttf` (and no
     `NotoSansCuneiform.ttf`) in the package. The dash-free, "Sans"-free
     `NotoCuneiform.ttf` is the only name; any other file name will not
     resolve.

The font's INTERNAL name tables are untouched, so a tool that reads the
font itself reports the family "Noto Sans Cuneiform" and the PostScript
name "NotoSansCuneiform-Regular". That is expected and harmless — the
URI above is what CodeBrix.Platform resolves.


GLYPH COVERAGE
========================================================================

Measured from the bundled font's `cmap`: 1569 codepoints, of which 1234
are cuneiform.

CUNEIFORM BLOCKS (1234 codepoints)

  U+12000..U+12399   922  Cuneiform (the whole assigned range of the
                          block)
  U+12400..U+1246E   111  Cuneiform Numbers and Punctuation — numeric
                          signs
  U+12470..U+12474   5    Cuneiform Numbers and Punctuation — word
                          dividers and colons (U+1246F is unassigned in
                          Unicode, hence the gap)
  U+12480..U+12543   196  Early Dynastic Cuneiform (the whole assigned
                          range of the block)

Landmarks verified present in the font:

  U+12000  CUNEIFORM SIGN A             U+12217  CUNEIFORM SIGN LUGAL
  U+1202D  CUNEIFORM SIGN AN            U+12079  CUNEIFORM SIGN DISH
  U+12038  CUNEIFORM SIGN ASH           U+12111  CUNEIFORM SIGN GISH
  U+1208D  CUNEIFORM SIGN E2            U+12157  CUNEIFORM SIGN KA
  U+12097  CUNEIFORM SIGN EN            U+121A0  CUNEIFORM SIGN KI
  U+1236A  CUNEIFORM SIGN ZU            U+12399  CUNEIFORM SIGN U U
  U+12401  CUNEIFORM NUMERIC SIGN THREE ASH
  U+12415  CUNEIFORM NUMERIC SIGN ONE GESH2
  U+12470  CUNEIFORM PUNCTUATION SIGN OLD ASSYRIAN WORD DIVIDER
  U+12471  CUNEIFORM PUNCTUATION SIGN VERTICAL COLON
  U+12474  CUNEIFORM PUNCTUATION SIGN DIAGONAL QUADCOLON
  U+12480  CUNEIFORM SIGN AB TIMES NUN TENU   (first Early Dynastic)
  U+12543  CUNEIFORM SIGN ZU5 TIMES THREE DISH TENU (last Early Dynastic)

  Every cuneiform codepoint is ASTRAL (above U+FFFF). There is no BMP
  cuneiform character to fall back on — see WRITING CUNEIFORM
  CHARACTERS.

SUPPORTING TEXT CHARACTERS (335 codepoints)

  Basic Latin U+0020..U+007E in full; most of Latin-1 Supplement; most
  of Latin Extended-A; a handful of Latin Extended-B (U+01CD..U+01CE,
  U+0218..U+021B, U+0237); modifier letters U+02C6..U+02DD; a subset
  of the combining diacritics U+0300..U+0328; U+1E80..U+1E85, U+1E9E,
  U+1EF2..U+1EF3; the common General Punctuation marks (U+2013, U+2014,
  quotes, bullet, ellipsis, guillemets); U+20AC EURO SIGN; U+2122 TRADE
  MARK SIGN; U+2212 MINUS SIGN; plus the control codepoints U+0000 and
  U+000D.

  There is NO Greek and NO Cyrillic text coverage in the shipped font.
  Do not use this font for Greek or Cyrillic prose.

  The supporting Latin exists for short labels, not for body text, and
  it does not include every letter used in scholarly romanization of
  cuneiform languages (check any accented or underdotted letter you
  need against the list above). Use a text font for prose.

By default CodeBrix.Platform looks for a character the requested font
lacks first in the framework's symbols font, then in
`FeatureConfiguration.Font.FallbackFontFamilies` (empty by default) and
then in the host machine's installed fonts; setting
`FeatureConfiguration.Font.RestrictToEmbeddedFonts = true` before the
first text is measured confines it to the fonts the application ships (the
PlayTest head always turns it on; the frame-buffer emulated head turns it
on when its launch contract asks for font isolation). A codepoint outside
the coverage above that no other font supplies renders as `.notdef` — and
this font draws a BOX for `.notdef`, so a miss shows up as a tofu box
rather than vanishing. Do not rely on host fonts: ship the fonts your text
needs.


METRICS: WIDE SIGNS AND TALL LINES
========================================================================

Cuneiform signs are far wider than Latin letters, and their widths vary
enormously. Measured from the bundled font (units per em = 1000):

  * Cuneiform advance widths run from about 0.42 em to about 4.6 em,
    with a median of about 1.5 em. Roughly one sign in five is wider
    than 2 em. A Latin capital "A" is about 0.64 em.
  * The font's ascent is 1596 units and its descent 690 units, so its
    natural line height is about 2.3 em — well over twice the font
    size, and taller than any of the family's text faces.

Consequences for layout:

  * Never size a cuneiform field by "characters": a fixed number of
    signs has no predictable width. Let the layout measure the text.
  * Expect cuneiform lines to be tall. Set `LineHeight` explicitly when
    a cuneiform run must sit in a paragraph of text-font lines, and
    expect to tune `FontSize` so the signs read at a size comparable to
    the surrounding prose.
  * Allow wrapping (`TextWrapping="Wrap"`) or horizontal scrolling for
    any line of more than a few signs; a single long sign is already
    several em wide.


SHAPING
========================================================================

The font has NO cuneiform-specific OpenType shaping: its GSUB features
(`ccmp`, `locl`, `ordn`) are registered for the Latin script only, and
its GPOS features (`kern`, `mark`, `mkmk`) serve the supporting Latin
set. Each cuneiform codepoint maps to exactly one glyph, drawn
left-to-right in codepoint order. Consequences:

  * Composite signs are ENCODED, not composed: a sign such as
    U+1207F CUNEIFORM SIGN DUB TIMES ESH2 is its own codepoint with its
    own glyph. Placing DUB next to ESH2 does not produce it.
  * Text direction is plain left-to-right; no bidi or vertical layout is
    involved.


WRITING CUNEIFORM CHARACTERS: XAML AND C# ESCAPES
========================================================================

Every codepoint in the U+12000..U+12543 range is ASTRAL (above U+FFFF).
That has two practical consequences: how you write the character, and
how .NET counts it.

IN XAML — use an XML numeric character reference, hexadecimal form:

    Text="&#x12217;"                       <!-- LUGAL             -->
    Text="&#x1208D;&#x121A0;"              <!-- E2 KI             -->
    Text="&#x12471;"                       <!-- vertical colon    -->

  * The `&#x....;` form takes the full Unicode scalar value — do NOT
    write a surrogate pair as two references.
  * XAML has no `\u` escape; a backslash escape in a XAML attribute is a
    literal backslash.
  * Decimal references (`&#74263;`) work too but are unreadable; prefer
    hex.
  * Pasting the literal character into a UTF-8 XAML file also works.

IN C# — use the 8-digit `\U` escape (capital U), or build it from the
scalar value:

    string lugal  = "\U00012217";                    // LUGAL
    string e2Ki   = "\U0001208D\U000121A0";          // E2 KI
    string sign   = char.ConvertFromUtf32(0x12000);  // computed at run time

  * `\U` takes exactly EIGHT hex digits; `\u` takes exactly four and
    cannot express an astral codepoint on its own.
  * The surrogate-pair form `"𒈗"` is equivalent, but the
    `\U` form is clearer.

WHAT .NET COUNTS

  "\U00012217".Length is 2 — an astral character is one Unicode scalar
  stored as two UTF-16 chars. So:

  * Never split, truncate or index such a string by `char` position
    (`Substring`, `s[i]`, a manual reverse) — you will cut a surrogate
    pair in half and produce an unrenderable lone surrogate.
  * Enumerate with `System.Globalization.StringInfo`,
    `text.AsSpan().EnumerateRunes()` or `char.ConvertToUtf32`, and build
    with `char.ConvertFromUtf32(int)`.
  * A TextBox `MaxLength` of 1 cannot hold one of these characters.


USING IT NEXT TO A TEXT FACE
========================================================================

This package supplies no text face and no fallback wiring of its own:
it carries no CODEBRIX-DEVELOP.json, so it declares no fallback list,
and the sibling CodeBrix.Platform.Fonts.Merriweather descriptor lists
only its own three Noto Serif companions. Put the cuneiform signs on
screen by switching `FontFamily` on the RUN that carries them:

    <TextBlock FontFamily="ms-appx:///CodeBrix.Platform.Fonts.Merriweather/Fonts/Merriweather.ttf">
      <Run Text="The sign for king is " />
      <Run Text="&#x12217;"
           FontFamily="ms-appx:///CodeBrix.Platform.Fonts.NotoCuneiform/Fonts/NotoCuneiform.ttf" />
      <Run Text="." />
    </TextBlock>

`<Run>` inherits everything from the parent `TextBlock` except what it
overrides, so the surrounding prose keeps the text font and only the
cuneiform run uses Noto Sans Cuneiform. The same applies to any element
that takes a `FontFamily`: `TextBlock`, `Run`, `TextBox`, `Button`
content, and so on.

Two things a per-run switch cannot do for you:

  * Optical matching. Noto Sans Cuneiform's signs are not designed to
    match a particular text face's weight or x-height, and they are
    much wider and taller than Latin letters (see METRICS); expect to
    tune `FontSize` and `LineHeight` rather than assuming the signs
    will sit correctly at the text's size.
  * Automatic selection. Nothing makes a text font "reach" this font for
    a codepoint it lacks unless the platform's fallback chain is
    configured to do so, and this package does not configure it. Assume
    you must name the font on the run.


CORE API REFERENCE
========================================================================

This package has no public managed API — the assembly deliberately
exports zero public types (a test pins that). The complete consumer
surface is two things:

  1. THE FONT URI — used as a `FontFamily` value in XAML or in code that
     builds XAML element trees:

       ms-appx:///CodeBrix.Platform.Fonts.NotoCuneiform/Fonts/NotoCuneiform.ttf

     with no `#` fragment.

  2. THE MANIFEST beside it, `NotoCuneiform.ttf.manifest`, whose single
     Normal / 400 / Normal entry is what a manifest-driven platform
     resolves to. There is nothing to choose: any weight/style/stretch
     request that resolves through this package lands on the one file.

There is no MSBuild target, no MSBuild property and no descriptor in
this package — unlike its text-face siblings, it injects nothing into
your build.

If a future iteration of this package exposes a managed API (for
example typed accessors returning font streams or paths for
non-CodeBrix.Platform consumers), it will live under the
`CodeBrix.Platform.Fonts.NotoCuneiform` root namespace and be
documented here.


WHAT IS IN THE NUGET PACKAGE
========================================================================

Consumer-visible layout of the produced nupkg:

  lib/net10.0/CodeBrix.Platform.Fonts.NotoCuneiform.dll
  lib/net10.0/CodeBrix.Platform.Fonts.NotoCuneiform.uprimarker
  lib/net10.0/CodeBrix.Platform.Fonts.NotoCuneiform/Fonts/NotoCuneiform.ttf
  lib/net10.0/CodeBrix.Platform.Fonts.NotoCuneiform/Fonts/NotoCuneiform.ttf.manifest
  AGENT-README.txt
  README.md
  OFL.txt
  THIRD-PARTY-NOTICES.txt
  icon-codebrix-128.png

The `lib/net10.0/CodeBrix.Platform.Fonts.NotoCuneiform/Fonts/` folder
name is load-bearing: the
`ms-appx:///CodeBrix.Platform.Fonts.NotoCuneiform/Fonts/...` URI
resolves relative to the assembly name, so the folder and the assembly
always carry the same name.


COMPLETE EXAMPLES
========================================================================

1. A single cuneiform sign
------------------------------------------------------------------------

    <TextBlock Text="&#x12217;"
               FontFamily="ms-appx:///CodeBrix.Platform.Fonts.NotoCuneiform/Fonts/NotoCuneiform.ttf"
               FontSize="48" />

2. A short sign legend
------------------------------------------------------------------------

    <StackPanel Orientation="Horizontal" Spacing="16">
      <TextBlock FontFamily="ms-appx:///CodeBrix.Platform.Fonts.NotoCuneiform/Fonts/NotoCuneiform.ttf"
                 FontSize="32"
                 Text="&#x12000; &#x1202D; &#x12097;" />
      <TextBlock FontFamily="ms-appx:///CodeBrix.Platform.Fonts.NotoCuneiform/Fonts/NotoCuneiform.ttf"
                 FontSize="32"
                 Text="&#x1208D; &#x121A0; &#x12217;" />
      <TextBlock FontFamily="ms-appx:///CodeBrix.Platform.Fonts.NotoCuneiform/Fonts/NotoCuneiform.ttf"
                 FontSize="32"
                 Text="&#x12079; &#x12401; &#x12415;" />
    </StackPanel>

3. Signs inside prose (per-run FontFamily switch)
------------------------------------------------------------------------

    <TextBlock FontFamily="ms-appx:///CodeBrix.Platform.Fonts.Merriweather/Fonts/Merriweather.ttf"
               FontSize="16"
               LineHeight="40"
               TextWrapping="Wrap">
      <Run Text="The sign E2 (" />
      <Run Text="&#x1208D;"
           FontFamily="ms-appx:///CodeBrix.Platform.Fonts.NotoCuneiform/Fonts/NotoCuneiform.ttf" />
      <Run Text=") means house; KI (" />
      <Run Text="&#x121A0;"
           FontFamily="ms-appx:///CodeBrix.Platform.Fonts.NotoCuneiform/Fonts/NotoCuneiform.ttf" />
      <Run Text=") means place." />
    </TextBlock>

4. Building the same text in C#
------------------------------------------------------------------------

    const string CuneiformFont =
        "ms-appx:///CodeBrix.Platform.Fonts.NotoCuneiform/Fonts/NotoCuneiform.ttf";

    // "\U0001208D" is the sign E2; "\U000121A0" the sign KI.
    string e2Ki = "\U0001208D\U000121A0";

    var block = new TextBlock();
    block.Inlines.Add(new Run { Text = "Written in cuneiform: " });
    block.Inlines.Add(new Run
    {
        Text = e2Ki,
        FontFamily = new FontFamily(CuneiformFont),
    });

  `TextBlock`, `Run` and `FontFamily` are CodeBrix.Platform types, not
  types from this package — take their namespaces and their exact
  constructors from that package's own documentation. What THIS package
  guarantees is the URI string and the codepoints.

5. Reading the font bytes without a CodeBrix.Platform host
------------------------------------------------------------------------

    // ms-appx:/// does not resolve in a console app or a unit test.
    // Locate the restored package content on disk instead:
    //   <nuget-cache>/codebrix.platform.fonts.notocuneiform.ofllicenseforever/
    //       <version>/lib/net10.0/
    //       CodeBrix.Platform.Fonts.NotoCuneiform/Fonts/NotoCuneiform.ttf
    byte[] fontBytes = System.IO.File.ReadAllBytes(pathToNotoCuneiformTtf);


MINIMUM VIABLE PROJECT
========================================================================

MyApp.csproj — the cuneiform font plus a text font (a real
CodeBrix.Platform head project also references the platform packages):

    <Project Sdk="Microsoft.NET.Sdk">

      <PropertyGroup>
        <TargetFramework>net10.0</TargetFramework>
      </PropertyGroup>

      <ItemGroup>
        <PackageReference Include="CodeBrix.Platform.Fonts.NotoCuneiform.OflLicenseForever" />
        <!-- a text face for the prose around the signs -->
        <PackageReference Include="CodeBrix.Platform.Fonts.Merriweather.OflLicenseForever" />
      </ItemGroup>

    </Project>

  This package needs no `SupportsFontManifest` setting and injects no
  MSBuild target; its font is always in the payload.

MainPage.xaml:

    <Page x:Class="MyApp.MainPage"
          xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
          xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
      <StackPanel Padding="24" Spacing="8">

        <TextBlock Text="&#x12217;"
                   FontFamily="ms-appx:///CodeBrix.Platform.Fonts.NotoCuneiform/Fonts/NotoCuneiform.ttf"
                   FontSize="64" />

        <TextBlock FontFamily="ms-appx:///CodeBrix.Platform.Fonts.Merriweather/Fonts/Merriweather.ttf"
                   FontSize="16"
                   LineHeight="40">
          <Run Text="The sign KI " />
          <Run Text="&#x121A0;"
               FontFamily="ms-appx:///CodeBrix.Platform.Fonts.NotoCuneiform/Fonts/NotoCuneiform.ttf" />
          <Run Text=" inline." />
        </TextBlock>

      </StackPanel>
    </Page>

If the signs come out blank or as boxes, the font is not in the payload
or the URI is wrong — check the spelling of the URI before suspecting
the font.


PERFORMANCE TIPS
========================================================================

  * This is a static asset carrier: there is no managed code on any hot
    path, and no MSBuild work either. The only cost is one ~1.4 MB font
    file in the app payload and one font load at first use.

  * Group sign runs. One `<Run>` carrying several signs costs less
    layout work than one `<Run>` per sign, and avoids repeated
    `FontFamily` switches inside a paragraph.

  * Long lines of very wide signs are expensive to re-wrap on every
    resize; give a cuneiform block a stable width where you can.


COMMON PITFALLS TO AVOID
========================================================================

  * Do not set Noto Sans Cuneiform as an application's default text
    font, and do not assign its URI to `DefaultTextFontFamily`. Its
    Latin coverage exists for labels; prose set in it will be missing
    characters, and everything else in the app inherits the cuneiform
    font's very tall line height.

  * NEVER add a `#FamilyName` fragment to the font URI. CodeBrix.Platform
    strips it during font resolution, so it never helps.

  * Do not write `NotoSansCuneiform-Regular.ttf` or
    `NotoSansCuneiform.ttf` in a URI. Neither upstream name exists in
    this package — the file is `NotoCuneiform.ttf`.

  * Do not request bold or italic. There is one face; any "bold" you get
    is synthetic.

  * Do not index or truncate strings containing cuneiform characters by
    `char` position — every one of them is a surrogate pair. See WRITING
    CUNEIFORM CHARACTERS.

  * Do not try to build composite signs by placing their components
    side by side. The font has no cuneiform shaping; a composite sign is
    its own codepoint. See SHAPING.

  * Do not size cuneiform fields by sign count, and do not assume the
    text font's line height. See METRICS.

  * Do not expect Greek or Cyrillic prose glyphs, or a complete set of
    scholarly romanization letters, from this font. Check the supporting
    character list in GLYPH COVERAGE.

  * Do not count on host fonts for codepoints this font lacks. By default
    the framework may borrow a glyph from an installed font, which a device
    or another machine may not have; under
    `FeatureConfiguration.Font.RestrictToEmbeddedFonts` (or wherever no font
    has the glyph) it renders as `.notdef`, which this font draws as a box.

  * `ms-appx:///` is a CodeBrix.Platform concept, not a .NET one. In a
    console app or unit test the URI will not resolve; locate the file on
    disk instead.

  * Do not expect this package to add a `.targets` file or a
    CODEBRIX-DEVELOP.json descriptor to your build. It has neither by
    design, so tooling that looks for a font descriptor will not find
    one here.


WHAT THIS PACKAGE DOES NOT DO
========================================================================

  * It exposes no public managed types, no font-loading helper and no
    glyph-metrics API. Referencing it gives you a file, not objects.
  * It does not transliterate, translate, look up or sort cuneiform
    signs. It is a set of glyphs, not a sign list or a language tool.
  * It is not a text face, and it must not be an application's default
    font.
  * It ships no variable font, no italics and no weights other than
    Regular — upstream publishes exactly one face.
  * It ships no buildTransitive `.targets` file and no
    CODEBRIX-DEVELOP.json descriptor, so it contributes no MSBuild
    target, no MSBuild property and no CodeBrix.Develop font choice.
  * It does not register itself as a fallback font for any text face,
    and it is not listed as one by the sibling
    CodeBrix.Platform.Fonts.Merriweather descriptor. Assume you must
    name this font explicitly on the run that needs it.
  * It does not install fonts into the operating system.
  * It does not make a system font available; whether host fonts are
    consulted for missing characters is CodeBrix.Platform's setting
    (`FeatureConfiguration.Font.RestrictToEmbeddedFonts`).
  * It has no runtime dependency on CodeBrix.Platform: nothing stops a
    non-platform project from referencing the package for the font file
    alone.


WORKING EXAMPLES ON GITHUB
========================================================================

The package's own test suite is the executable specification of every
claim above about what ships:

  https://github.com/ellisnet/CodeBrix.Platform.Fonts.NotoCuneiform/tree/main/tests/CodeBrix.Platform.Fonts.NotoCuneiform.Tests

  ContentManifestTests.cs     — the manifest deserializes, holds exactly
                                one entry, covers only weight 400,
                                Normal stretch and upright, points at the
                                dash-free `NotoCuneiform.ttf`, is rooted at
                                `ms-appx:///CodeBrix.Platform.Fonts.NotoCuneiform/Fonts/`
                                and names a file that exists.
  ContentFilePresenceTests.cs — exactly one `.ttf` ships, no dash-bearing
                                file survives, no upstream "Regular" name
                                token survives, and the `.uprimarker` is
                                present and empty.
  AssemblyMetadataTests.cs    — the assembly is named
                                `CodeBrix.Platform.Fonts.NotoCuneiform`,
                                targets .NET 10 and exports no public
                                types.

Repository root (README.md has a short XAML snippet too):

  https://github.com/ellisnet/CodeBrix.Platform.Fonts.NotoCuneiform


QUICK REFERENCE CARD
========================================================================

Package id .... CodeBrix.Platform.Fonts.NotoCuneiform.OflLicenseForever
License ....... OFL-1.1 (acceptance required; no Reserved Font Name)
Dependencies .. none          Target ........ .NET 10 or later
Public types .. none          Descriptor .... none (no CODEBRIX-DEVELOP.json)
MSBuild ....... none (no .targets file, no properties)

THE ONE URI

  ms-appx:///CodeBrix.Platform.Fonts.NotoCuneiform/Fonts/NotoCuneiform.ttf

  * no `#FamilyName` fragment, ever
  * one face only: Normal style, weight 400, Normal stretch

COVERAGE (1569 codepoints; 1234 cuneiform)

  U+12000..U+12399   Cuneiform                              922
  U+12400..U+1246E   Cuneiform Numbers (numeric signs)      111
  U+12470..U+12474   Cuneiform Punctuation                    5
  U+12480..U+12543   Early Dynastic Cuneiform               196
  Latin/punctuation for labels                              335
  no Greek or Cyrillic prose glyphs; no other scripts

HANDY CODEPOINTS

  A ......... U+12000    E2 (house) ..... U+1208D
  AN ........ U+1202D    KI (place) ..... U+121A0
  ASH ....... U+12038    LUGAL (king) ... U+12217
  DISH ...... U+12079    EN ............. U+12097
  vertical colon ........ U+12471
  Old Assyrian word divider U+12470

METRICS

  advance widths ~0.42 em .. ~4.6 em (median ~1.5 em)
  natural line height ~2.3 em — set LineHeight next to text fonts

ESCAPES

  XAML .......... Text="&#x12217;"      (hex XML character reference)
  C# ............ "\U00012217"          (exactly 8 hex digits)
  C# (computed) . char.ConvertFromUtf32(0x12217)
  Length ........ "\U00012217".Length == 2 — never split by char index

RULES

  * Script companion font — pair it with a text font; never make it the
    default.
  * Switch FontFamily per <Run>; nothing selects this font for you.
  * No shaping: composite signs are their own codepoints.
  * Do not rely on host fonts; uncovered codepoints no font supplies render
    as a .notdef box.
