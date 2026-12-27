using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XL → DDS.</summary>
public sealed class JxlToDdsLogic : ConversionPairLogicBase
{
    public override string From => "jxl";
    public override string To => "dds";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XL to DDS";
}
