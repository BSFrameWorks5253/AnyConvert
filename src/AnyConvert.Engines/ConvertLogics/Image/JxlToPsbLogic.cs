using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XL → PSB.</summary>
public sealed class JxlToPsbLogic : ConversionPairLogicBase
{
    public override string From => "jxl";
    public override string To => "psb";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XL to PSB";
}
