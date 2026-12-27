using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for BMP → CUR.</summary>
public sealed class BmpToCurLogic : ConversionPairLogicBase
{
    public override string From => "bmp";
    public override string To => "cur";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "BMP to CUR";
}
