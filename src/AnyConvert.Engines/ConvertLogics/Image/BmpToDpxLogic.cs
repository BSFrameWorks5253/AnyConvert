using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for BMP → DPX.</summary>
public sealed class BmpToDpxLogic : ConversionPairLogicBase
{
    public override string From => "bmp";
    public override string To => "dpx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "BMP to DPX";
}
