using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for BMP → Valve Texture (VTF).</summary>
public sealed class BmpToVtfLogic : ConversionPairLogicBase
{
    public override string From => "bmp";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "BMP to Valve Texture (VTF)";
}
