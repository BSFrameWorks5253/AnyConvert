using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TGA → XBM.</summary>
public sealed class TgaToXbmLogic : ConversionPairLogicBase
{
    public override string From => "tga";
    public override string To => "xbm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TGA to XBM";
}
