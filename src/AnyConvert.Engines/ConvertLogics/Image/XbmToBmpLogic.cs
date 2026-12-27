using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XBM → BMP.</summary>
public sealed class XbmToBmpLogic : ConversionPairLogicBase
{
    public override string From => "xbm";
    public override string To => "bmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XBM to BMP";
}
