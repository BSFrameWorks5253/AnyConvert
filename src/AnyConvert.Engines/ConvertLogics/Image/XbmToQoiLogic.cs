using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XBM → QOI.</summary>
public sealed class XbmToQoiLogic : ConversionPairLogicBase
{
    public override string From => "xbm";
    public override string To => "qoi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XBM to QOI";
}
