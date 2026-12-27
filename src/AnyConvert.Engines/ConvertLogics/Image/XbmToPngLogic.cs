using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XBM → PNG.</summary>
public sealed class XbmToPngLogic : ConversionPairLogicBase
{
    public override string From => "xbm";
    public override string To => "png";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XBM to PNG";
}
