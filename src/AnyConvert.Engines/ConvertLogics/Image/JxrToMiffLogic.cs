using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XR → MIFF.</summary>
public sealed class JxrToMiffLogic : ConversionPairLogicBase
{
    public override string From => "jxr";
    public override string To => "miff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XR to MIFF";
}
