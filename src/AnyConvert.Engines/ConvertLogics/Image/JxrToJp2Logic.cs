using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XR → JPEG 2000.</summary>
public sealed class JxrToJp2Logic : ConversionPairLogicBase
{
    public override string From => "jxr";
    public override string To => "jp2";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XR to JPEG 2000";
}
