using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XBM → SGI.</summary>
public sealed class XbmToSgiLogic : ConversionPairLogicBase
{
    public override string From => "xbm";
    public override string To => "sgi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XBM to SGI";
}
