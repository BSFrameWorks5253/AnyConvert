using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XR → HEIC.</summary>
public sealed class JxrToHeicLogic : ConversionPairLogicBase
{
    public override string From => "jxr";
    public override string To => "heic";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XR to HEIC";
}
