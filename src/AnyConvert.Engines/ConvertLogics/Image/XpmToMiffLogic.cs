using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XPM → MIFF.</summary>
public sealed class XpmToMiffLogic : ConversionPairLogicBase
{
    public override string From => "xpm";
    public override string To => "miff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XPM to MIFF";
}
