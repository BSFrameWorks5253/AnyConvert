using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenEXR → PNG.</summary>
public sealed class ExrToPngLogic : ConversionPairLogicBase
{
    public override string From => "exr";
    public override string To => "png";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenEXR to PNG";
}
