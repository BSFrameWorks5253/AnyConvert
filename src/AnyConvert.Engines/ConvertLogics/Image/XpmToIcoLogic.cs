using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XPM → ICO.</summary>
public sealed class XpmToIcoLogic : ConversionPairLogicBase
{
    public override string From => "xpm";
    public override string To => "ico";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XPM to ICO";
}
