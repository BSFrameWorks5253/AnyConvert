using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenEXR → TIFF.</summary>
public sealed class ExrToTiffLogic : ConversionPairLogicBase
{
    public override string From => "exr";
    public override string To => "tiff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenEXR to TIFF";
}
