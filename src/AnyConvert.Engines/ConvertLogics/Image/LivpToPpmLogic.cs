using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Live Photo (LIVP) → PPM.</summary>
public sealed class LivpToPpmLogic : ConversionPairLogicBase
{
    public override string From => "livp";
    public override string To => "ppm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Live Photo (LIVP) to PPM";
}
