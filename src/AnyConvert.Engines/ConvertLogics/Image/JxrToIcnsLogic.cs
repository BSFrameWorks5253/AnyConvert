using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XR → ICNS.</summary>
public sealed class JxrToIcnsLogic : ConversionPairLogicBase
{
    public override string From => "jxr";
    public override string To => "icns";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XR to ICNS";
}
