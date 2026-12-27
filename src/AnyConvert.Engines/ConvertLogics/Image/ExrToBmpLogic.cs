using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenEXR → BMP.</summary>
public sealed class ExrToBmpLogic : ConversionPairLogicBase
{
    public override string From => "exr";
    public override string To => "bmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenEXR to BMP";
}
