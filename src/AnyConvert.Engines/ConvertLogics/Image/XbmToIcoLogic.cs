using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XBM → ICO.</summary>
public sealed class XbmToIcoLogic : ConversionPairLogicBase
{
    public override string From => "xbm";
    public override string To => "ico";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XBM to ICO";
}
