using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIF → Valve Texture (VTF).</summary>
public sealed class GifToVtfLogic : ConversionPairLogicBase
{
    public override string From => "gif";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIF to Valve Texture (VTF)";
}
