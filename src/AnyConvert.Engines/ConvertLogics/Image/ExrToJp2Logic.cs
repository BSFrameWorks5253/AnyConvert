using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenEXR → JPEG 2000.</summary>
public sealed class ExrToJp2Logic : ConversionPairLogicBase
{
    public override string From => "exr";
    public override string To => "jp2";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenEXR to JPEG 2000";
}
