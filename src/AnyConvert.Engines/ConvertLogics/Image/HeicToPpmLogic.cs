using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for HEIC → PPM.</summary>
public sealed class HeicToPpmLogic : ConversionPairLogicBase
{
    public override string From => "heic";
    public override string To => "ppm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "HEIC to PPM";
}
