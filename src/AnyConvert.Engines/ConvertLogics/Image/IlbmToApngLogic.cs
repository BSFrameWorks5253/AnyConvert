using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for IFF ILBM (Deluxe Paint) → APNG.</summary>
public sealed class IlbmToApngLogic : ConversionPairLogicBase
{
    public override string From => "ilbm";
    public override string To => "apng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "IFF ILBM (Deluxe Paint) to APNG";
}
