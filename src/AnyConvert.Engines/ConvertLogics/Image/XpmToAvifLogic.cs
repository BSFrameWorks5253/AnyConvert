using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XPM → AVIF.</summary>
public sealed class XpmToAvifLogic : ConversionPairLogicBase
{
    public override string From => "xpm";
    public override string To => "avif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XPM to AVIF";
}
