using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XBM → PFM.</summary>
public sealed class XbmToPfmLogic : ConversionPairLogicBase
{
    public override string From => "xbm";
    public override string To => "pfm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XBM to PFM";
}
