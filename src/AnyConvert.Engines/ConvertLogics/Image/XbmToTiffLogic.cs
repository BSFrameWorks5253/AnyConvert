using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XBM → TIFF.</summary>
public sealed class XbmToTiffLogic : ConversionPairLogicBase
{
    public override string From => "xbm";
    public override string To => "tiff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XBM to TIFF";
}
