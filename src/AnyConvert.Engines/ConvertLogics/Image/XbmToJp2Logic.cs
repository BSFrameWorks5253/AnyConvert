using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XBM → JPEG 2000.</summary>
public sealed class XbmToJp2Logic : ConversionPairLogicBase
{
    public override string From => "xbm";
    public override string To => "jp2";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XBM to JPEG 2000";
}
