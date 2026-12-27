using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for IFF ILBM (Deluxe Paint) → AVIF.</summary>
public sealed class IlbmToAvifLogic : ConversionPairLogicBase
{
    public override string From => "ilbm";
    public override string To => "avif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "IFF ILBM (Deluxe Paint) to AVIF";
}
