using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XR → PNG.</summary>
public sealed class JxrToPngLogic : ConversionPairLogicBase
{
    public override string From => "jxr";
    public override string To => "png";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XR to PNG";
}
