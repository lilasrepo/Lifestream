using Dalamud.Interface.FontIdentifier;
using Dalamud.Interface.ManagedFontAtlas;
using System;
using System.Globalization;
using System.Numerics;

namespace Lifestream.Services;

/// <summary>
/// porting-note: TC-only. Dalamud's ImGui never finishes a font atlas build when a font source starts on a
/// texture with no room for any of its glyphs: it retries forever and leaks memory. The default font at 32px
/// (Microsoft JhengHei UI plus Dalamud's own Chinese fallback) hits this. Here every font gets its own atlas,
/// the small glyph sets are packed first and the Chinese glyphs last, so each source starts with free space.
/// </summary>
internal sealed class BadgeFontHandle : IDisposable
{
    private static readonly ushort[] BaseRanges = [0x0020, 0x33FF, 0];
    private static readonly ushort[] ChineseRanges = [0x3400, 0xFFEF, 0];

    private readonly IFontAtlas Atlas;
    public IFontHandle Handle { get; }

    private BadgeFontHandle(string name, FontAtlasBuildStepDelegate build)
    {
        Atlas = Svc.PluginInterface.UiBuilder.CreateFontAtlas(FontAtlasAutoRebuildMode.Async, debugName: name);
        Handle = Atlas.NewDelegateFontHandle(build);
    }

    public static BadgeFontHandle Text(string name, float sizePx) => new(name, e => e.OnPreBuild(tk =>
    {
        // Other font kinds draw their glyphs from the game's own textures or pick their own fallback.
        if(Svc.PluginInterface.UiBuilder.DefaultFontSpec is not SingleFontSpec { FontId: SystemFontId } spec)
        {
            tk.AddDalamudDefaultFont(sizePx);
            return;
        }
        var font = (spec with { SizePx = sizePx, GlyphRanges = BaseRanges }).AddToBuildToolkit(tk);
        tk.AddGameSymbol(new() { SizePx = sizePx, MergeFont = font });
        tk.AttachWindowsDefaultFont(CultureInfo.GetCultureInfo("zh-TW"), new()
        {
            SizePx = sizePx,
            GlyphRanges = ChineseRanges,
            MergeFont = font,
            GlyphOffset = new Vector2(0, MathF.Round(sizePx * (spec.LineHeight - 1) / 2)),
        });
        tk.Font = font;
    }));

    public static BadgeFontHandle Icons(string name, float sizePx) =>
        new(name, e => e.OnPreBuild(tk => tk.AddFontAwesomeIconFont(new() { SizePx = sizePx })));

    public void Dispose()
    {
        Handle.Dispose();
        Atlas.Dispose();
    }
}
