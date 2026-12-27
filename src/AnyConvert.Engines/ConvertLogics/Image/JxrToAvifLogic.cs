using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XR → AVIF.</summary>
public sealed class JxrToAvifLogic : ConversionPairLogicBase
{
    public override string From => "jxr";
    public override string To => "avif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XR to AVIF";
}
