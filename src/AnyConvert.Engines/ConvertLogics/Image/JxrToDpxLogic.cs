using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XR → DPX.</summary>
public sealed class JxrToDpxLogic : ConversionPairLogicBase
{
    public override string From => "jxr";
    public override string To => "dpx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XR to DPX";
}
