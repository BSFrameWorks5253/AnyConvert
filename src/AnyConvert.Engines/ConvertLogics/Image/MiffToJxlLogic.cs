using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MIFF → JPEG XL.</summary>
public sealed class MiffToJxlLogic : ConversionPairLogicBase
{
    public override string From => "miff";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MIFF to JPEG XL";
}
