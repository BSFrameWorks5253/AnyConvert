using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for BMP → HEIC.</summary>
public sealed class BmpToHeicLogic : ConversionPairLogicBase
{
    public override string From => "bmp";
    public override string To => "heic";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "BMP to HEIC";
}
