using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XPM → QOI.</summary>
public sealed class XpmToQoiLogic : ConversionPairLogicBase
{
    public override string From => "xpm";
    public override string To => "qoi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XPM to QOI";
}
