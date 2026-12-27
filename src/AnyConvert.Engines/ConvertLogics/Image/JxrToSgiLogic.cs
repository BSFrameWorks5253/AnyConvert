using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XR → SGI.</summary>
public sealed class JxrToSgiLogic : ConversionPairLogicBase
{
    public override string From => "jxr";
    public override string To => "sgi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XR to SGI";
}
