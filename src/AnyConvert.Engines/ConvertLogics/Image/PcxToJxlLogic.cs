using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PCX → JPEG XL.</summary>
public sealed class PcxToJxlLogic : ConversionPairLogicBase
{
    public override string From => "pcx";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PCX to JPEG XL";
}
