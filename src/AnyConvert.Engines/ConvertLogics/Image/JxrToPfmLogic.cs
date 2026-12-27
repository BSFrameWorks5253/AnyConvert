using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XR → PFM.</summary>
public sealed class JxrToPfmLogic : ConversionPairLogicBase
{
    public override string From => "jxr";
    public override string To => "pfm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XR to PFM";
}
