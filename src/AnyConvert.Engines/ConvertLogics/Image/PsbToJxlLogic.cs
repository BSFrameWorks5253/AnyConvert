using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSB → JPEG XL.</summary>
public sealed class PsbToJxlLogic : ConversionPairLogicBase
{
    public override string From => "psb";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSB to JPEG XL";
}
