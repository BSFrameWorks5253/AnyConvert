using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XPM → PCX.</summary>
public sealed class XpmToPcxLogic : ConversionPairLogicBase
{
    public override string From => "xpm";
    public override string To => "pcx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XPM to PCX";
}
