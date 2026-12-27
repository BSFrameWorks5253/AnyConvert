using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for BMP → DDS.</summary>
public sealed class BmpToDdsLogic : ConversionPairLogicBase
{
    public override string From => "bmp";
    public override string To => "dds";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "BMP to DDS";
}
