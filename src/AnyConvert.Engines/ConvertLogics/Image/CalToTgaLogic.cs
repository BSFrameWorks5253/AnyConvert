using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CALS raster → TGA.</summary>
public sealed class CalToTgaLogic : ConversionPairLogicBase
{
    public override string From => "cal";
    public override string To => "tga";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CALS raster to TGA";
}
