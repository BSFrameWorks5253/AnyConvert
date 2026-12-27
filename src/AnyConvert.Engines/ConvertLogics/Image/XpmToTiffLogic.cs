using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XPM → TIFF.</summary>
public sealed class XpmToTiffLogic : ConversionPairLogicBase
{
    public override string From => "xpm";
    public override string To => "tiff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XPM to TIFF";
}
