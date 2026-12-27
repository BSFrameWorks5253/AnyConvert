using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XPM → SGI.</summary>
public sealed class XpmToSgiLogic : ConversionPairLogicBase
{
    public override string From => "xpm";
    public override string To => "sgi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XPM to SGI";
}
