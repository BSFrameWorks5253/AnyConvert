using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XPM → DPX.</summary>
public sealed class XpmToDpxLogic : ConversionPairLogicBase
{
    public override string From => "xpm";
    public override string To => "dpx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XPM to DPX";
}
