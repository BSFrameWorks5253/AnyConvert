using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Valve Texture (VTF) → PPM.</summary>
public sealed class VtfToPpmLogic : ConversionPairLogicBase
{
    public override string From => "vtf";
    public override string To => "ppm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Valve Texture (VTF) to PPM";
}
