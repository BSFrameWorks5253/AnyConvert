using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Aseprite → PPM.</summary>
public sealed class AsepriteToPpmLogic : ConversionPairLogicBase
{
    public override string From => "aseprite";
    public override string To => "ppm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Aseprite to PPM";
}
