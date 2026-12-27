using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XR → ICO.</summary>
public sealed class JxrToIcoLogic : ConversionPairLogicBase
{
    public override string From => "jxr";
    public override string To => "ico";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XR to ICO";
}
