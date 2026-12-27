using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XPM → CUR.</summary>
public sealed class XpmToCurLogic : ConversionPairLogicBase
{
    public override string From => "xpm";
    public override string To => "cur";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XPM to CUR";
}
