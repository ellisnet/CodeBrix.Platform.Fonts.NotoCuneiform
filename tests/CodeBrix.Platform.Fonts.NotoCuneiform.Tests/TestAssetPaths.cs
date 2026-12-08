using System;
using System.IO;

namespace CodeBrix.Platform.Fonts.NotoCuneiform.Tests;

internal static class TestAssetPaths
{
    public static string TestAssetsRoot { get; } =
        Path.Combine(AppContext.BaseDirectory, "TestAssets");

    public static string FontsFolder { get; } =
        Path.Combine(TestAssetsRoot, "Fonts");

    public static string ManifestPath { get; } =
        Path.Combine(FontsFolder, "NotoCuneiform.ttf.manifest");

    public static string FontPath { get; } =
        Path.Combine(FontsFolder, "NotoCuneiform.ttf");

    public static string UprimarkerPath { get; } =
        Path.Combine(TestAssetsRoot, "CodeBrix.Platform.Fonts.NotoCuneiform.uprimarker");
}
