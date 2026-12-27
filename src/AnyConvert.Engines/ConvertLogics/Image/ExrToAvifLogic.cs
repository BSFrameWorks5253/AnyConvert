using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenEXR → AVIF.</summary>
public sealed class ExrToAvifLogic : ConversionPairLogicBase
{
    public override string From => "exr";
    public override string To => "avif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenEXR to AVIF";
}
