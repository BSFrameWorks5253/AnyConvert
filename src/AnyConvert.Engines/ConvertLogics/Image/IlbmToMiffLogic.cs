using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for IFF ILBM (Deluxe Paint) → MIFF.</summary>
public sealed class IlbmToMiffLogic : ConversionPairLogicBase
{
    public override string From => "ilbm";
    public override string To => "miff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "IFF ILBM (Deluxe Paint) to MIFF";
}
