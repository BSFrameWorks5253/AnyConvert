using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XBM → PCX.</summary>
public sealed class XbmToPcxLogic : ConversionPairLogicBase
{
    public override string From => "xbm";
    public override string To => "pcx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XBM to PCX";
}
