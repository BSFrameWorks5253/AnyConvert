using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XBM → GIF.</summary>
public sealed class XbmToGifLogic : ConversionPairLogicBase
{
    public override string From => "xbm";
    public override string To => "gif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XBM to GIF";
}
