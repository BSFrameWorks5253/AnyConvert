using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XR → TIFF.</summary>
public sealed class JxrToTiffLogic : ConversionPairLogicBase
{
    public override string From => "jxr";
    public override string To => "tiff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XR to TIFF";
}
