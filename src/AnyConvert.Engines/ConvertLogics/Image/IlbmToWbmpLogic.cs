using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for IFF ILBM (Deluxe Paint) → WBMP.</summary>
public sealed class IlbmToWbmpLogic : ConversionPairLogicBase
{
    public override string From => "ilbm";
    public override string To => "wbmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "IFF ILBM (Deluxe Paint) to WBMP";
}
