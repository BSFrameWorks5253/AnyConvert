using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XL → MNG.</summary>
public sealed class JxlToMngLogic : ConversionPairLogicBase
{
    public override string From => "jxl";
    public override string To => "mng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XL to MNG";
}
