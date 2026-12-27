using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CUR → JPEG XL.</summary>
public sealed class CurToJxlLogic : ConversionPairLogicBase
{
    public override string From => "cur";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CUR to JPEG XL";
}
