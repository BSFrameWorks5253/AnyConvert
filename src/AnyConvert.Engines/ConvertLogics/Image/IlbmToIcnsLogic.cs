using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for IFF ILBM (Deluxe Paint) → ICNS.</summary>
public sealed class IlbmToIcnsLogic : ConversionPairLogicBase
{
    public override string From => "ilbm";
    public override string To => "icns";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "IFF ILBM (Deluxe Paint) to ICNS";
}
