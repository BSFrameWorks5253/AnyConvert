using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for IFF ILBM (Deluxe Paint) → PPM.</summary>
public sealed class IlbmToPpmLogic : ConversionPairLogicBase
{
    public override string From => "ilbm";
    public override string To => "ppm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "IFF ILBM (Deluxe Paint) to PPM";
}
