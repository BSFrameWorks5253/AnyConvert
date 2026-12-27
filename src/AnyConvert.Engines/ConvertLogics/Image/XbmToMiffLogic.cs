using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XBM → MIFF.</summary>
public sealed class XbmToMiffLogic : ConversionPairLogicBase
{
    public override string From => "xbm";
    public override string To => "miff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XBM to MIFF";
}
