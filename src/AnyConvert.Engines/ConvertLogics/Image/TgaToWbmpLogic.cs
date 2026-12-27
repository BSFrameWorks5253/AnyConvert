using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TGA → WBMP.</summary>
public sealed class TgaToWbmpLogic : ConversionPairLogicBase
{
    public override string From => "tga";
    public override string To => "wbmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TGA to WBMP";
}
