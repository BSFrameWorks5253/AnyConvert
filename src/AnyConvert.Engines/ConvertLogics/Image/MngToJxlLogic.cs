using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MNG → JPEG XL.</summary>
public sealed class MngToJxlLogic : ConversionPairLogicBase
{
    public override string From => "mng";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MNG to JPEG XL";
}
