using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XL → ICO.</summary>
public sealed class JxlToIcoLogic : ConversionPairLogicBase
{
    public override string From => "jxl";
    public override string To => "ico";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XL to ICO";
}
