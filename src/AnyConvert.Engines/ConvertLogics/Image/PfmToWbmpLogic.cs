using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PFM → WBMP.</summary>
public sealed class PfmToWbmpLogic : ConversionPairLogicBase
{
    public override string From => "pfm";
    public override string To => "wbmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PFM to WBMP";
}
