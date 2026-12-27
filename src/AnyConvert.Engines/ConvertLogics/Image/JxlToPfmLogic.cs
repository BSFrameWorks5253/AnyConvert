using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XL → PFM.</summary>
public sealed class JxlToPfmLogic : ConversionPairLogicBase
{
    public override string From => "jxl";
    public override string To => "pfm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XL to PFM";
}
