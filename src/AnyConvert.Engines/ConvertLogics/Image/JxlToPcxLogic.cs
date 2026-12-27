using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XL → PCX.</summary>
public sealed class JxlToPcxLogic : ConversionPairLogicBase
{
    public override string From => "jxl";
    public override string To => "pcx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XL to PCX";
}
