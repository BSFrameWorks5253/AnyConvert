using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenEXR → PCX.</summary>
public sealed class ExrToPcxLogic : ConversionPairLogicBase
{
    public override string From => "exr";
    public override string To => "pcx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenEXR to PCX";
}
