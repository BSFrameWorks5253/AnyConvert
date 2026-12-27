using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XR → QOI.</summary>
public sealed class JxrToQoiLogic : ConversionPairLogicBase
{
    public override string From => "jxr";
    public override string To => "qoi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XR to QOI";
}
