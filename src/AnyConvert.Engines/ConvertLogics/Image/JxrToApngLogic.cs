using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XR → APNG.</summary>
public sealed class JxrToApngLogic : ConversionPairLogicBase
{
    public override string From => "jxr";
    public override string To => "apng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XR to APNG";
}
