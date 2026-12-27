using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PFM → XBM.</summary>
public sealed class PfmToXbmLogic : ConversionPairLogicBase
{
    public override string From => "pfm";
    public override string To => "xbm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PFM to XBM";
}
