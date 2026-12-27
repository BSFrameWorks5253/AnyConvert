using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XPM → JPEG 2000.</summary>
public sealed class XpmToJp2Logic : ConversionPairLogicBase
{
    public override string From => "xpm";
    public override string To => "jp2";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XPM to JPEG 2000";
}
