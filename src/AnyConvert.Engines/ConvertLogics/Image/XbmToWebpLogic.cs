using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XBM → WEBP.</summary>
public sealed class XbmToWebpLogic : ConversionPairLogicBase
{
    public override string From => "xbm";
    public override string To => "webp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XBM to WEBP";
}
