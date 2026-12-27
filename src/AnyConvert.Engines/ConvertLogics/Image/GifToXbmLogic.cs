using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIF → XBM.</summary>
public sealed class GifToXbmLogic : ConversionPairLogicBase
{
    public override string From => "gif";
    public override string To => "xbm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIF to XBM";
}
