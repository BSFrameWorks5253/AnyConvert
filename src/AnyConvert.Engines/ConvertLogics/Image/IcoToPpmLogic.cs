using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICO → PPM.</summary>
public sealed class IcoToPpmLogic : ConversionPairLogicBase
{
    public override string From => "ico";
    public override string To => "ppm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICO to PPM";
}
