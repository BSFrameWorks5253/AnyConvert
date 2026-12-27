using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TGA → Valve Texture (VTF).</summary>
public sealed class TgaToVtfLogic : ConversionPairLogicBase
{
    public override string From => "tga";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TGA to Valve Texture (VTF)";
}
