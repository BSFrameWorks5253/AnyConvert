using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICO → JPEG XL.</summary>
public sealed class IcoToJxlLogic : ConversionPairLogicBase
{
    public override string From => "ico";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICO to JPEG XL";
}
