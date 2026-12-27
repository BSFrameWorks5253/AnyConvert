using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XL → JPEG 2000.</summary>
public sealed class JxlToJp2Logic : ConversionPairLogicBase
{
    public override string From => "jxl";
    public override string To => "jp2";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XL to JPEG 2000";
}
