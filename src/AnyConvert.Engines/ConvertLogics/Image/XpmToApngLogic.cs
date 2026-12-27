using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XPM → APNG.</summary>
public sealed class XpmToApngLogic : ConversionPairLogicBase
{
    public override string From => "xpm";
    public override string To => "apng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XPM to APNG";
}
