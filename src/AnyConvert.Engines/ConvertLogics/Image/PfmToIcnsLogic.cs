using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PFM → ICNS.</summary>
public sealed class PfmToIcnsLogic : ConversionPairLogicBase
{
    public override string From => "pfm";
    public override string To => "icns";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PFM to ICNS";
}
