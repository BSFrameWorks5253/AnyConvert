using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XPM → PNG.</summary>
public sealed class XpmToPngLogic : ConversionPairLogicBase
{
    public override string From => "xpm";
    public override string To => "png";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XPM to PNG";
}
