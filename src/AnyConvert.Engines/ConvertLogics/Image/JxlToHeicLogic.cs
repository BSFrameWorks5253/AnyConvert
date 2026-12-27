using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XL → HEIC.</summary>
public sealed class JxlToHeicLogic : ConversionPairLogicBase
{
    public override string From => "jxl";
    public override string To => "heic";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XL to HEIC";
}
