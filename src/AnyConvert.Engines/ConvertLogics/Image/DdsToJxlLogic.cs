using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DDS → JPEG XL.</summary>
public sealed class DdsToJxlLogic : ConversionPairLogicBase
{
    public override string From => "dds";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DDS to JPEG XL";
}
