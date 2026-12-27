using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PNG → Valve Texture (VTF).</summary>
public sealed class PngToVtfLogic : ConversionPairLogicBase
{
    public override string From => "png";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PNG to Valve Texture (VTF)";
}
