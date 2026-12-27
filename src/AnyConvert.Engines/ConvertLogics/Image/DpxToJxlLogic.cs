using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DPX → JPEG XL.</summary>
public sealed class DpxToJxlLogic : ConversionPairLogicBase
{
    public override string From => "dpx";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DPX to JPEG XL";
}
