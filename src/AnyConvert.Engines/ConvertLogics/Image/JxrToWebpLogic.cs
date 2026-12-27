using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XR → WEBP.</summary>
public sealed class JxrToWebpLogic : ConversionPairLogicBase
{
    public override string From => "jxr";
    public override string To => "webp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XR to WEBP";
}
