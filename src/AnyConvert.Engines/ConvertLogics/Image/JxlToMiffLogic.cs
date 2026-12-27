using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XL → MIFF.</summary>
public sealed class JxlToMiffLogic : ConversionPairLogicBase
{
    public override string From => "jxl";
    public override string To => "miff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XL to MIFF";
}
