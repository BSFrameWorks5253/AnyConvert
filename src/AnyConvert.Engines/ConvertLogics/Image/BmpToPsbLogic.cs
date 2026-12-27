using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for BMP → PSB.</summary>
public sealed class BmpToPsbLogic : ConversionPairLogicBase
{
    public override string From => "bmp";
    public override string To => "psb";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "BMP to PSB";
}
