using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for BMP → PSD.</summary>
public sealed class BmpToPsdLogic : ConversionPairLogicBase
{
    public override string From => "bmp";
    public override string To => "psd";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "BMP to PSD";
}
