using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for BMP → MIFF.</summary>
public sealed class BmpToMiffLogic : ConversionPairLogicBase
{
    public override string From => "bmp";
    public override string To => "miff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "BMP to MIFF";
}
