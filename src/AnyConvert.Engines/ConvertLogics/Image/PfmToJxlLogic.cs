using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PFM → JPEG XL.</summary>
public sealed class PfmToJxlLogic : ConversionPairLogicBase
{
    public override string From => "pfm";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PFM to JPEG XL";
}
