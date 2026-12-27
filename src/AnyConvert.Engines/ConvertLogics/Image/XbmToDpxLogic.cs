using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XBM → DPX.</summary>
public sealed class XbmToDpxLogic : ConversionPairLogicBase
{
    public override string From => "xbm";
    public override string To => "dpx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XBM to DPX";
}
