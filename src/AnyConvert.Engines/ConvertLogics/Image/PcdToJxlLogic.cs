using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Photo CD → JPEG XL.</summary>
public sealed class PcdToJxlLogic : ConversionPairLogicBase
{
    public override string From => "pcd";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Photo CD to JPEG XL";
}
